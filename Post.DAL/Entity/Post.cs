using NetTopologySuite.Geometries;

namespace Post.DAL.Entity;

public class Post
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public Point Location { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
