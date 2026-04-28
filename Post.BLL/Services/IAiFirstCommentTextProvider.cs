namespace Post.BLL.Services;

public interface IAiFirstCommentTextProvider
{
    Task<string> GetFirstCommentTextAsync(string postDescription, CancellationToken ct = default);
}
