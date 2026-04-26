namespace Geo.BLL.DTO;

public class CreateFieldDto
{
    public string Name { get; set; } = string.Empty;
    public List<List<double>> Coordinates { get; set; } = new();
}
