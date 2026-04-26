using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Post.API.Infrastructure;
using Post.BLL.DTO;
using Post.BLL.Services.Interfaces;

namespace Post.API.Controllers;

[ApiController]
[Route("api/posts/{postId:guid}/comments")]
[Authorize]
public class PostCommentsController : ControllerBase
{
    private readonly IPostService _posts;

    public PostCommentsController(IPostService posts)
    {
        _posts = posts;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CommentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetList(Guid postId, CancellationToken ct)
    {
        var auth = Request.Headers.Authorization.FirstOrDefault();
        var list = await _posts.GetCommentsAsync(postId, auth, ct);
        return Ok(list);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CommentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(Guid postId, [FromBody] CreateCommentRequest request, CancellationToken ct)
    {
        var userId = User.GetAgroScoutUserId();
        if (userId == Guid.Empty)
            return Unauthorized();
        try
        {
            var auth = Request.Headers.Authorization.FirstOrDefault();
            var created = await _posts.AddCommentAsync(postId, userId, request, auth, ct);
            return CreatedAtAction(nameof(GetList), new { postId }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
