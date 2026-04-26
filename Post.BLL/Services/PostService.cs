using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using Post.BLL.DTO;
using Post.BLL.Messaging;
using Post.BLL.Services.Interfaces;
using Post.DAL.Context;
using Post.DAL.Entity;
using EntityPost = Post.DAL.Entity.Post;

namespace Post.BLL.Services;

public class PostService : IPostService
{
    public static readonly Guid AiAssistantUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    private readonly PostDbContext _db;
    private readonly IPostEventPublisher _events;
    private readonly IAiFirstCommentTextProvider _aiFirstComment;
    private readonly IUserPublicProfileProvider _profiles;

    public PostService(
        PostDbContext db,
        IPostEventPublisher events,
        IAiFirstCommentTextProvider aiFirstComment,
        IUserPublicProfileProvider profiles)
    {
        _db = db;
        _events = events;
        _aiFirstComment = aiFirstComment;
        _profiles = profiles;
    }

    public async Task<PostResponse> CreateAsync(Guid userId, CreatePostRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.ImageUrl))
            throw new ArgumentException("Пост має містити фотографію (завантажте файл або вкажіть URL).");

        var point = new Point(request.Longitude, request.Latitude) { SRID = 4326 };

        var post = new EntityPost
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Description = request.Description,
            ImageUrl = request.ImageUrl.Trim(),
            Location = point,
            CreatedAt = DateTime.UtcNow,
            IsVerified = false,
            TrustScore = 0,
            ExpertConfirmationCount = 0
        };

        _db.Posts.Add(post);
        await _db.SaveChangesAsync(ct);

        var aiText = await _aiFirstComment.GetFirstCommentTextAsync(request.Description, ct);
        var aiComment = new PostComment
        {
            Id = Guid.NewGuid(),
            PostId = post.Id,
            UserId = AiAssistantUserId,
            Text = aiText,
            CreatedAt = DateTime.UtcNow,
            IsAiGenerated = true
        };
        _db.PostComments.Add(aiComment);
        await _db.SaveChangesAsync(ct);

        var aiDto = MapCommentResponse(aiComment);
        await _events.PublishNewCommentAsync(post.Id, aiDto, ct);

        return await GetByIdRequiredAsync(post.Id, ct);
    }

    public async Task<IReadOnlyList<PostResponse>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Posts
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => MapToResponse(p))
            .ToListAsync(ct);
    }

    public async Task<PostResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var post = await _db.Posts.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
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
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => MapToResponse(p))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<PostResponse>> GetPostsNearAsync(double lat, double lon, double radiusMeters, CancellationToken ct = default)
    {
        if (radiusMeters <= 0)
            throw new ArgumentOutOfRangeException(nameof(radiusMeters), "Radius must be positive.");
        if (lat is < -90 or > 90)
            throw new ArgumentOutOfRangeException(nameof(lat), "Latitude must be between -90 and 90.");
        if (lon is < -180 or > 180)
            throw new ArgumentOutOfRangeException(nameof(lon), "Longitude must be between -180 and 180.");

        var rows = await _db.Posts
            .FromSqlInterpolated($"""
                SELECT "Id", "UserId", "Description", "ImageUrl", "Location", "CreatedAt", "IsVerified", "TrustScore", "ExpertConfirmationCount"
                FROM "Posts"
                WHERE ST_DWithin(
                    "Location"::geography,
                    ST_SetSRID(ST_MakePoint({lon}, {lat}), 4326)::geography,
                    {radiusMeters}
                )
                ORDER BY "CreatedAt" DESC
                """)
            .AsNoTracking()
            .ToListAsync(ct);

        return rows.Select(MapToResponse).ToList();
    }

    public async Task<IReadOnlyList<CommentResponse>> GetCommentsAsync(Guid postId, string? authorizationHeader, CancellationToken ct = default)
    {
        var rows = await _db.PostComments.AsNoTracking()
            .Where(c => c.PostId == postId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(ct);
        var list = rows.Select(MapCommentResponse).ToList();
        return await ApplyAuthorInfoAsync(list, authorizationHeader, ct);
    }

    public async Task<CommentResponse> AddCommentAsync(
        Guid postId,
        Guid userId,
        CreateCommentRequest request,
        string? authorizationHeader,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
            throw new ArgumentException("Текст коментаря обов'язковий.");

        var exists = await _db.Posts.AnyAsync(p => p.Id == postId, ct);
        if (!exists)
            throw new KeyNotFoundException("Пост не знайдено.");

        var comment = new PostComment
        {
            Id = Guid.NewGuid(),
            PostId = postId,
            UserId = userId,
            Text = request.Text.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsAiGenerated = false
        };
        _db.PostComments.Add(comment);
        await _db.SaveChangesAsync(ct);

        var dto = MapCommentResponse(comment);
        var enriched = (await ApplyAuthorInfoAsync(new[] { dto }, authorizationHeader, ct))[0];
        await _events.PublishNewCommentAsync(postId, enriched, ct);
        return enriched;
    }

    public async Task<PostResponse?> VerifyByExpertAsync(Guid postId, Guid expertUserId, CancellationToken ct = default)
    {
        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == postId, ct);
        if (post is null)
            return null;

        if (post.UserId == expertUserId)
            throw new InvalidOperationException("Не можна підтвердити власний пост.");

        var alreadyConfirmed = await _db.PostExpertConfirmations
            .AnyAsync(x => x.PostId == postId && x.ExpertUserId == expertUserId, ct);
        if (alreadyConfirmed)
            return await GetByIdAsync(postId, ct);

        _db.PostExpertConfirmations.Add(new PostExpertConfirmation
        {
            Id = Guid.NewGuid(),
            PostId = postId,
            ExpertUserId = expertUserId,
            CreatedAt = DateTime.UtcNow
        });

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Два паралельні запити: обидва пройшли AnyAsync до COMMIT першого → unique (PostId, ExpertUserId).
            if (await _db.PostExpertConfirmations.AnyAsync(
                    x => x.PostId == postId && x.ExpertUserId == expertUserId, ct))
                return await GetByIdAsync(postId, ct);
            throw;
        }

        var count = await _db.PostExpertConfirmations.CountAsync(x => x.PostId == postId, ct);
        var trust = Math.Min(100, count * 33);
        var verified = count >= 3;

        await _db.Posts
            .Where(p => p.Id == postId)
            .ExecuteUpdateAsync(
                s => s.SetProperty(p => p.ExpertConfirmationCount, count)
                    .SetProperty(p => p.TrustScore, trust)
                    .SetProperty(p => p.IsVerified, verified),
                ct);

        return await GetByIdAsync(postId, ct);
    }

    private async Task<PostResponse> GetByIdRequiredAsync(Guid id, CancellationToken ct)
    {
        var post = await _db.Posts.AsNoTracking().FirstAsync(p => p.Id == id, ct);
        return MapToResponse(post);
    }

    private static PostResponse MapToResponse(EntityPost p) => new()
    {
        Id = p.Id,
        UserId = p.UserId,
        Description = p.Description,
        ImageUrl = p.ImageUrl,
        Latitude = p.Location.Y,
        Longitude = p.Location.X,
        CreatedAt = p.CreatedAt,
        IsVerified = p.IsVerified,
        TrustScore = p.TrustScore,
        ExpertConfirmationCount = p.ExpertConfirmationCount
    };

    private static CommentResponse MapCommentResponse(PostComment c) => new()
    {
        Id = c.Id,
        PostId = c.PostId,
        UserId = c.UserId,
        Text = c.Text,
        CreatedAt = c.CreatedAt,
        IsAiGenerated = c.IsAiGenerated
    };

    private async Task<IReadOnlyList<CommentResponse>> ApplyAuthorInfoAsync(
        IReadOnlyList<CommentResponse> comments,
        string? authorizationHeader,
        CancellationToken ct)
    {
        var ids = comments
            .Where(c => !c.IsAiGenerated && c.UserId != Guid.Empty)
            .Select(c => c.UserId)
            .Distinct()
            .ToList();
        if (ids.Count == 0)
            return comments;

        var map = await _profiles.GetByUserIdsAsync(ids, authorizationHeader, ct);

        return comments.Select(c =>
        {
            if (c.IsAiGenerated || c.UserId == Guid.Empty || !map.TryGetValue(c.UserId, out var a))
                return c;

            return c with
            {
                AuthorFirstName = string.IsNullOrWhiteSpace(a.FirstName) ? null : a.FirstName,
                AuthorLastName = string.IsNullOrWhiteSpace(a.LastName) ? null : a.LastName,
                AuthorRole = string.IsNullOrWhiteSpace(a.Role) ? null : a.Role
            };
        }).ToList();
    }
}
