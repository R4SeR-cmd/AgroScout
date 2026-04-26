namespace Geo.BLL.DTO;

public class FieldDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<List<double>> Coordinates { get; set; } = new();
}
