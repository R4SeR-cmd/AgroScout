using User.BLL.Constants;

namespace AgroScout.UnitTests;

public class UserRolesTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Normalize_EmptyRole_ReturnsScout(string? role)
    {
        var result = UserRoles.Normalize(role);

        Assert.Equal(UserRoles.Scout, result);
    }

    [Theory]
    [InlineData("expert")]
    [InlineData("EXPERT")]
    [InlineData(" Expert ")]
    public void Normalize_ExpertDifferentCase_ReturnsExpert(string role)
    {
        var result = UserRoles.Normalize(role);

        Assert.Equal(UserRoles.Expert, result);
    }

    [Fact]
    public void Normalize_InvalidRole_ThrowsArgumentOutOfRangeException()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            UserRoles.Normalize("Admin"));

        Assert.Equal("role", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Admin")]
    public void IsValid_InvalidRole_ReturnsFalse(string? role)
    {
        var result = UserRoles.IsValid(role);

        Assert.False(result);
    }
}
