namespace Post.BLL.Services.Interfaces;

public sealed record CommentAuthorInfo(string FirstName, string LastName, string Role);

public interface IUserPublicProfileProvider
{
    Task<IReadOnlyDictionary<Guid, CommentAuthorInfo>> GetByUserIdsAsync(
        IReadOnlyCollection<Guid> userIds,
        string? authorizationHeaderValue,
        CancellationToken cancellationToken = default);
}
