using Geo.BLL.Mapping;
using Geo.DAL.Entity;

namespace AgroScout.UnitTests;

public class FieldMapperTests
{
    [Fact]
    public void ToDto_FieldWithPolygon_ReturnsIdNameAndCoordinates()
    {
        var fieldId = Guid.NewGuid();
        var coordinates = new List<List<double>>
        {
            new() { 30.5234, 50.4501 },
            new() { 30.5244, 50.4501 },
            new() { 30.5244, 50.4511 },
            new() { 30.5234, 50.4501 }
        };
        var field = new Field
        {
            Id = fieldId,
            Name = "Test field",
            Area = FieldMapper.CreatePolygon4326(coordinates)
        };

        var dto = FieldMapper.ToDto(field);

        Assert.Equal(fieldId, dto.Id);
        Assert.Equal("Test field", dto.Name);
        Assert.Equal(coordinates, dto.Coordinates);
    }

    [Fact]
    public void CreatePolygon4326_ClosedRing_ReturnsPolygonWithSrid4326()
    {
        var coordinates = new List<List<double>>
        {
            new() { 30.5234, 50.4501 },
            new() { 30.5244, 50.4501 },
            new() { 30.5244, 50.4511 },
            new() { 30.5234, 50.4501 }
        };

        var polygon = FieldMapper.CreatePolygon4326(coordinates);

        Assert.Equal(4326, polygon.SRID);
        Assert.Equal(4, polygon.ExteriorRing.NumPoints);
    }

    [Fact]
    public void CreatePolygon4326_NotClosedRing_ThrowsArgumentException()
    {
        var coordinates = new List<List<double>>
        {
            new() { 30.5234, 50.4501 },
            new() { 30.5244, 50.4501 },
            new() { 30.5244, 50.4511 },
            new() { 30.5239, 50.4506 }
        };

        var exception = Assert.Throws<ArgumentException>(() =>
            FieldMapper.CreatePolygon4326(coordinates));

        Assert.Contains("must be closed", exception.Message);
    }

    [Fact]
    public void CreatePolygon4326_FewerThanFourPoints_ThrowsArgumentException()
    {
        var coordinates = new List<List<double>>
        {
            new() { 30.5234, 50.4501 },
            new() { 30.5244, 50.4501 },
            new() { 30.5234, 50.4501 }
        };

        var exception = Assert.Throws<ArgumentException>(() =>
            FieldMapper.CreatePolygon4326(coordinates));

        Assert.Contains("at least 4 points", exception.Message);
    }
}
