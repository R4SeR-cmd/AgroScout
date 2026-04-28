using Microsoft.AspNetCore.SignalR;
using Post.API.Hubs;
using Post.BLL.DTO;
using Post.BLL.Messaging;

namespace Post.API.Services;

public sealed class SignalRPostEventPublisher : IPostEventPublisher
{
    private readonly IHubContext<PostHub> _hub;

    public SignalRPostEventPublisher(IHubContext<PostHub> hub)
    {
        _hub = hub;
    }

    public Task PublishNewCommentAsync(Guid postId, CommentResponse comment, CancellationToken ct = default) =>
        _hub.Clients.Group(PostHub.PostGroupName(postId)).SendAsync("NewComment", comment, ct);
}
