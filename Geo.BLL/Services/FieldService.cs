using Geo.BLL.DTO;
using Geo.BLL.Mapping;
using Geo.BLL.Services.Interfaces;
using Geo.DAL.Entity;
using Geo.DAL.Repositories;

namespace Geo.BLL.Services;

public class FieldService : IFieldService
{
    private readonly IFieldRepository _fields;
    private readonly IPostSpatialReadRepository _postsSpatial;

    public FieldService(IFieldRepository fields, IPostSpatialReadRepository postsSpatial)
    {
        _fields = fields;
        _postsSpatial = postsSpatial;
    }

    public async Task<FieldDto> CreateAsync(Guid userId, CreateFieldDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Field name is required.");

        var area = FieldMapper.CreatePolygon4326(dto.Coordinates);

        var entity = new Field
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = dto.Name.Trim(),
            Area = area
        };

        var saved = await _fields.AddAsync(entity, ct);
        return FieldMapper.ToDto(saved);
    }

    public async Task<IReadOnlyList<FieldDto>> GetAllForUserAsync(Guid userId, CancellationToken ct = default)
    {
        var list = await _fields.GetByUserIdAsync(userId, ct);
        return list.Select(FieldMapper.ToDto).ToList();
    }

    public async Task<FieldDto?> GetByIdAsync(Guid userId, Guid fieldId, CancellationToken ct = default)
    {
        var field = await _fields.GetByIdForUserAsync(fieldId, userId, ct);
        return field is null ? null : FieldMapper.ToDto(field);
    }

    public Task<bool> DeleteAsync(Guid userId, Guid fieldId, CancellationToken ct = default) =>
        _fields.DeleteAsync(fieldId, userId, ct);

    public async Task<IReadOnlyList<PostInFieldDto>?> GetPostsInsideFieldAsync(
        Guid userId,
        Guid fieldId,
        CancellationToken ct = default)
    {
        var field = await _fields.GetByIdForUserAsync(fieldId, userId, ct);
        if (field is null)
            return null;

        var rows = await _postsSpatial.GetPostsWithinFieldAsync(fieldId, userId, ct);
        return rows.Select(r => new PostInFieldDto
        {
            Id = r.Id,
            UserId = r.UserId,
            Description = r.Description,
            ImageUrl = r.ImageUrl,
            Latitude = r.Latitude,
            Longitude = r.Longitude,
            CreatedAt = r.CreatedAt,
            IsVerified = r.IsVerified,
            TrustScore = r.TrustScore,
            ExpertConfirmationCount = r.ExpertConfirmationCount
        }).ToList();
    }
}
