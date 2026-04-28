namespace Geo.BLL.DTO;

public class PostInFieldDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsVerified { get; set; }
    public int TrustScore { get; set; }
    public int ExpertConfirmationCount { get; set; }
}
