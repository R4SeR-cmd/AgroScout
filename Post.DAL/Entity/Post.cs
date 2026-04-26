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

    /// <summary>Після підтвердження щонайменше трьома різними експертами.</summary>
    public bool IsVerified { get; set; }

    /// <summary>0–100, зростає з кількістю підтверджень експертів.</summary>
    public int TrustScore { get; set; }

    /// <summary>Кількість унікальних експертів, що підтвердили діагноз (денормалізовано).</summary>
    public int ExpertConfirmationCount { get; set; }

    public ICollection<PostComment> Comments { get; set; } = new List<PostComment>();
    public ICollection<PostExpertConfirmation> ExpertConfirmations { get; set; } = new List<PostExpertConfirmation>();
}
