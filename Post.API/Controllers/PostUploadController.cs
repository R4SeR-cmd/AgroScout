using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Post.API.Infrastructure;

namespace Post.API.Controllers;

[ApiController]
[Route("api/posts")]
[Authorize]
public class PostUploadController : ControllerBase
{
    private const long MaxUploadBytes = 15 * 1024 * 1024;
    private static readonly string[] AllowedExt = [".jpg", ".jpeg", ".png", ".webp", ".gif"];
    private readonly IWebHostEnvironment _env;

    public PostUploadController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpPost("upload")]
    [RequestSizeLimit(MaxUploadBytes)]
    [ProducesResponseType(typeof(UploadImageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Upload([FromForm] IFormFile file, CancellationToken ct)
    {
        var userId = User.GetAgroScoutUserId();
        if (userId == Guid.Empty)
            return Unauthorized();

        if (file is null || file.Length == 0)
            return BadRequest("Файл порожній.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (string.IsNullOrEmpty(ext) || !AllowedExt.Contains(ext))
            return BadRequest("Дозволені формати: " + string.Join(", ", AllowedExt));

        var uploads = Path.Combine(_env.ContentRootPath, "uploads");
        Directory.CreateDirectory(uploads);

        var name = $"{userId:N}_{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(uploads, name);

        await using (var stream = System.IO.File.Create(fullPath))
            await file.CopyToAsync(stream, ct);

        var publicPath = $"/uploads/{name}";
        return Ok(new UploadImageResponse(publicPath));
    }
}

public record UploadImageResponse(string ImageUrl);
