using Post.BLL.DTO;

namespace Post.BLL.Services.Interfaces;

public interface IPostService
{
    Task<PostResponse> CreateAsync(Guid userId, CreatePostRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<PostResponse>> GetAllAsync(CancellationToken ct = default);
    Task<PostResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<PostResponse>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
}
