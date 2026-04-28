namespace Post.DAL.Entity;

/// <summary>Підтвердження діагнозу експертом (унікальна пара пост + експерт).</summary>
public class PostExpertConfirmation
{
    public Guid Id { get; set; }
    public Guid PostId { get; set; }
    public Guid ExpertUserId { get; set; }
    public DateTime CreatedAt { get; set; }

    public Post Post { get; set; } = null!;
}
