using Post.BLL.DTO;

namespace Post.BLL.Messaging;

public interface IPostEventPublisher
{
    Task PublishNewCommentAsync(Guid postId, CommentResponse comment, CancellationToken ct = default);
}
