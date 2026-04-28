using NetTopologySuite.Geometries;

namespace Geo.DAL.Entity;

public class Field
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Polygon Area { get; set; } = null!;
}
