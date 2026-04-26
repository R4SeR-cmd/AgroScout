namespace AI.BLL.DTO;

public sealed class DiagnoseRequest
{
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
}
