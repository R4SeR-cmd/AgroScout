namespace Post.BLL.DTO;

public record PostResponse
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string Description { get; init; } = string.Empty;
    public string ImageUrl { get; init; } = string.Empty;
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public DateTime CreatedAt { get; init; }
    public bool IsVerified { get; init; }
    public int TrustScore { get; init; }
    public int ExpertConfirmationCount { get; init; }
}
