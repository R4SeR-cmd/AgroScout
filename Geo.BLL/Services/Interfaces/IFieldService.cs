using Geo.BLL.DTO;

namespace Geo.BLL.Services.Interfaces;

public interface IFieldService
{
    Task<FieldDto> CreateAsync(Guid userId, CreateFieldDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<FieldDto>> GetAllForUserAsync(Guid userId, CancellationToken ct = default);
    Task<FieldDto?> GetByIdAsync(Guid userId, Guid fieldId, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid userId, Guid fieldId, CancellationToken ct = default);
    /// <summary>Returns null when the field does not exist or does not belong to the user.</summary>
    Task<IReadOnlyList<PostInFieldDto>?> GetPostsInsideFieldAsync(Guid userId, Guid fieldId, CancellationToken ct = default);
}
