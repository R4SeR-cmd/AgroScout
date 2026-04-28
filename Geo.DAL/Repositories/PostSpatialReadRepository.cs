using Geo.DAL.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Geo.DAL.Repositories;

public class PostSpatialReadRepository : IPostSpatialReadRepository
{
    private readonly GeoDbContext _db;

    public PostSpatialReadRepository(GeoDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<PostSpatialRow>> GetPostsWithinFieldAsync(
        Guid fieldId,
        Guid userId,
        CancellationToken ct = default)
    {
        var conn = _db.Database.GetDbConnection();
        await _db.Database.OpenConnectionAsync(ct);
        try
        {
            await using var cmd = (NpgsqlCommand)conn.CreateCommand();
            cmd.CommandText = """
                SELECT
                    p."Id",
                    p."UserId",
                    p."Description",
                    COALESCE(p."ImageUrl", '') AS image_url,
                    ST_Y(p."Location"::geometry) AS lat,
                    ST_X(p."Location"::geometry) AS lon,
                    p."CreatedAt",
                    COALESCE(p."IsVerified", false) AS is_verified,
                    COALESCE(p."TrustScore", 0) AS trust_score,
                    COALESCE(p."ExpertConfirmationCount", 0) AS expert_confirmation_count
                FROM "Posts" p
                INNER JOIN "Fields" f ON f."Id" = @field_id AND f."UserId" = @user_id
                WHERE ST_Within(p."Location"::geometry, f."Area"::geometry)
                ORDER BY p."CreatedAt" DESC
                """;
            cmd.Parameters.Add(new NpgsqlParameter("field_id", fieldId));
            cmd.Parameters.Add(new NpgsqlParameter("user_id", userId));

            var list = new List<PostSpatialRow>();
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                list.Add(new PostSpatialRow(
                    reader.GetGuid(reader.GetOrdinal("Id")),
                    reader.GetGuid(reader.GetOrdinal("UserId")),
                    reader.GetString(reader.GetOrdinal("Description")),
                    reader.GetString(reader.GetOrdinal("image_url")),
                    reader.GetDouble(reader.GetOrdinal("lat")),
                    reader.GetDouble(reader.GetOrdinal("lon")),
                    reader.GetFieldValue<DateTime>(reader.GetOrdinal("CreatedAt")),
                    reader.GetBoolean(reader.GetOrdinal("is_verified")),
                    reader.GetInt32(reader.GetOrdinal("trust_score")),
                    reader.GetInt32(reader.GetOrdinal("expert_confirmation_count"))
                ));
            }

            return list;
        }
        finally
        {
            await _db.Database.CloseConnectionAsync();
        }
    }
}
