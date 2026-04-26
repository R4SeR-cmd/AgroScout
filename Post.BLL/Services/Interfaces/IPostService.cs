using Post.BLL.DTO;

namespace Post.BLL.Services.Interfaces;

public interface IPostService
{
    Task<PostResponse> CreateAsync(Guid userId, CreatePostRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<PostResponse>> GetAllAsync(CancellationToken ct = default);
    Task<PostResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<PostResponse>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);

    /// <summary>Posts within <paramref name="radiusMeters"/> of (lat, lon), using PostGIS geography (meters).</summary>
    Task<IReadOnlyList<PostResponse>> GetPostsNearAsync(double lat, double lon, double radiusMeters, CancellationToken ct = default);

    Task<IReadOnlyList<CommentResponse>> GetCommentsAsync(Guid postId, string? authorizationHeader, CancellationToken ct = default);

    Task<CommentResponse> AddCommentAsync(
        Guid postId,
        Guid userId,
        CreateCommentRequest request,
        string? authorizationHeader,
        CancellationToken ct = default);

    /// <summary>Експерт підтверджує діагноз. Після 3 унікальних експертів пост стає Verified.</summary>
    Task<PostResponse?> VerifyByExpertAsync(Guid postId, Guid expertUserId, CancellationToken ct = default);
}
