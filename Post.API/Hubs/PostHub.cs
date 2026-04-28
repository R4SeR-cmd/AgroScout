using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Post.API.Hubs;

[Authorize]
public sealed class PostHub : Hub
{
    public static string PostGroupName(Guid postId) => $"post-{postId}";

    public Task JoinPost(Guid postId) =>
        Groups.AddToGroupAsync(Context.ConnectionId, PostGroupName(postId));

    public Task LeavePost(Guid postId) =>
        Groups.RemoveFromGroupAsync(Context.ConnectionId, PostGroupName(postId));
}
