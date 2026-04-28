using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Post.API.Infrastructure;
using Post.BLL.DTO;
using Post.BLL.Services.Interfaces;

namespace Post.API.Controllers;

[ApiController]
[Route("api/posts")]
[Authorize]
public class PostController : ControllerBase
{
    private readonly IPostService _postService;

    public PostController(IPostService postService)
    {
        _postService = postService;
    }

    /// <summary>Create a new post about field state</summary>
    [HttpPost]
    [ProducesResponseType(typeof(PostResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePostRequest request, CancellationToken ct)
    {
        var userId = User.GetAgroScoutUserId();
        if (userId == Guid.Empty)
            return Unauthorized();

        try
        {
            var post = await _postService.CreateAsync(userId, request, ct);
            return CreatedAtAction(nameof(GetById), new { id = post.Id }, post);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Підтвердження діагнозу експертом (роль Expert). Після 3 унікальних експертів пост Verified.</summary>
    [HttpPost("{id:guid}/verify")]
    [Authorize(Roles = "Expert")]
    [ProducesResponseType(typeof(PostResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Verify(Guid id, CancellationToken ct)
    {
        var expertId = User.GetAgroScoutUserId();
        if (expertId == Guid.Empty)
            return Unauthorized();
        try
        {
            var post = await _postService.VerifyByExpertAsync(id, expertId, ct);
            return post is null ? NotFound() : Ok(post);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Get all posts</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PostResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var posts = await _postService.GetAllAsync(ct);
        return Ok(posts);
    }

    /// <summary>Find posts within radius (meters) of the given coordinates (PostGIS).</summary>
    [HttpGet("near")]
    [ProducesResponseType(typeof(IReadOnlyList<PostResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPostsNear(
        [FromQuery] double lat,
        [FromQuery] double lon,
        [FromQuery] double radius,
        CancellationToken ct)
    {
        try
        {
            var posts = await _postService.GetPostsNearAsync(lat, lon, radius, ct);
            return Ok(posts);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Get posts by user Id (літерали user/me — перед шаблоном id:guid).</summary>
    [HttpGet("user/{userId:guid}")]
    [ProducesResponseType(typeof(IReadOnlyList<PostResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByUserId(Guid userId, CancellationToken ct)
    {
        var posts = await _postService.GetByUserIdAsync(userId, ct);
        return Ok(posts);
    }

    /// <summary>Get current user's posts</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(IReadOnlyList<PostResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyPosts(CancellationToken ct)
    {
        var userId = User.GetAgroScoutUserId();
        if (userId == Guid.Empty)
            return Unauthorized();

        var posts = await _postService.GetByUserIdAsync(userId, ct);
        return Ok(posts);
    }

    /// <summary>Get post by Id</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PostResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var post = await _postService.GetByIdAsync(id, ct);
        return post is null ? NotFound() : Ok(post);
    }

    /// <summary>Delete post (only own posts)</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var userId = User.GetAgroScoutUserId();
        if (userId == Guid.Empty)
            return Unauthorized();

        var deleted = await _postService.DeleteAsync(id, userId, ct);
        return deleted ? NoContent() : NotFound();
    }
}
