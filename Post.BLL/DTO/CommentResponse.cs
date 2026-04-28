namespace Post.BLL.DTO;

public record CommentResponse
{
    public Guid Id { get; init; }
    public Guid PostId { get; init; }
    public Guid UserId { get; init; }
    public string Text { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public bool IsAiGenerated { get; init; }

    public string? AuthorFirstName { get; init; }
    public string? AuthorLastName { get; init; }
    public string? AuthorRole { get; init; }
}
