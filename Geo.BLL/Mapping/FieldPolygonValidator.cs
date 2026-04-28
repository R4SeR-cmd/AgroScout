namespace Geo.BLL.Mapping;

internal static class FieldPolygonValidator
{
    private const double Tolerance = 1e-9;

    public static void ValidateClosedLonLatRing(IReadOnlyList<List<double>> coordinates)
    {
        if (coordinates is null || coordinates.Count < 4)
            throw new ArgumentException("A closed polygon ring must contain at least 4 points (including the closing vertex).");

        foreach (var pt in coordinates)
        {
            if (pt is null || pt.Count < 2)
                throw new ArgumentException("Each coordinate must be [longitude, latitude].");
        }

        var first = coordinates[0];
        var last = coordinates[^1];
        if (Math.Abs(first[0] - last[0]) > Tolerance || Math.Abs(first[1] - last[1]) > Tolerance)
            throw new ArgumentException("Polygon ring must be closed: the first and last coordinates must be identical (longitude, latitude).");
    }
}
