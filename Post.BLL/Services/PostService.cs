using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using Post.BLL.DTO;
using Post.BLL.Services.Interfaces;
using Post.DAL.Context;
using EntityPost = Post.DAL.Entity.Post;

namespace Post.BLL.Services;

public class PostService : IPostService
{
    private readonly PostDbContext _db;

    public PostService(PostDbContext db)
    {
        _db = db;
    }

    public async Task<PostResponse> CreateAsync(Guid userId, CreatePostRequest request, CancellationToken ct = default)
    {
        var point = new Point(request.Longitude, request.Latitude) { SRID = 4326 };

        var post = new EntityPost
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Description = request.Description,
            ImageUrl = request.ImageUrl ?? string.Empty,
            Location = point,
            CreatedAt = DateTime.UtcNow
        };

        _db.Posts.Add(post);
        await _db.SaveChangesAsync(ct);

        return MapToResponse(post);
    }

    public async Task<IReadOnlyList<PostResponse>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Posts
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => MapToResponse(p))
            .ToListAsync(ct);
    }

    public async Task<PostResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var post = await _db.Posts.FindAsync([id], ct);
        return post is null ? null : MapToResponse(post);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var post = await _db.Posts.FindAsync([id], ct);
        if (post is null || post.UserId != userId)
            return false;

        _db.Posts.Remove(post);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<PostResponse>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await _db.Posts
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => MapToResponse(p))
            .ToListAsync(ct);
    }

    private static PostResponse MapToResponse(EntityPost p) => new()
    {
        Id = p.Id,
        UserId = p.UserId,
        Description = p.Description,
        ImageUrl = p.ImageUrl,
        Latitude = p.Location.Y,
        Longitude = p.Location.X,
        CreatedAt = p.CreatedAt
    };
}
