using Geo.BLL.DTO;
using Geo.DAL.Entity;
using NetTopologySuite.Geometries;

namespace Geo.BLL.Mapping;

public static class FieldMapper
{
    public static FieldDto ToDto(Field field)
    {
        var ring = field.Area.ExteriorRing;
        var coords = ring.Coordinates.Select(c => new List<double> { c.X, c.Y }).ToList();
        return new FieldDto
        {
            Id = field.Id,
            Name = field.Name,
            Coordinates = coords
        };
    }

    public static Polygon CreatePolygon4326(IReadOnlyList<List<double>> coordinateLists)
    {
        FieldPolygonValidator.ValidateClosedLonLatRing(coordinateLists);

        var coords = coordinateLists
            .Select(c => new Coordinate(c[0], c[1]))
            .ToArray();

        var factory = NetTopologySuite.NtsGeometryServices.Instance.CreateGeometryFactory(4326);
        var shell = factory.CreateLinearRing(coords);
        return factory.CreatePolygon(shell);
    }
}
