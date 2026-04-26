namespace AI.BLL.DTO;

public sealed class DiagnoseResponse
{
    public string Label { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public string Comment { get; set; } = string.Empty;
    public IReadOnlyList<string> Checklist { get; set; } = Array.Empty<string>();
    public string Severity { get; set; } = "unknown";
}
