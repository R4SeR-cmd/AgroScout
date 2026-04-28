namespace Geo.DAL.Repositories;

/// <summary>Read-only access to Post rows in the same database for spatial queries.</summary>
public interface IPostSpatialReadRepository
{
    Task<IReadOnlyList<PostSpatialRow>> GetPostsWithinFieldAsync(Guid fieldId, Guid userId, CancellationToken ct = default);
}

public sealed record PostSpatialRow(
    Guid Id,
    Guid UserId,
    string Description,
    string ImageUrl,
    double Latitude,
    double Longitude,
    DateTime CreatedAt,
    bool IsVerified,
    int TrustScore,
    int ExpertConfirmationCount);
