namespace Post.BLL.DTO;

public record CreateCommentRequest
{
    public string Text { get; init; } = string.Empty;
}
