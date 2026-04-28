namespace Post.BLL.DTO;

public record CreatePostRequest
{
    public string Description { get; init; } = string.Empty;
    public string? ImageUrl { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
}
