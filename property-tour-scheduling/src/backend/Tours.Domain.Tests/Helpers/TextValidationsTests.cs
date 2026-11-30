using Tours.Domain.Helpers;

namespace Tours.Domain.Tests.Helpers;

public class TextValidationsTests
{
    [Fact]
    public void Required_TrimsValue()
    {
        Assert.Equal("Ana", TextValidations.Required("  Ana  ", 10, "code", "Name"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("12345678901")]
    public void Required_EmptyOrTooLong_Throws(string? value)
    {
        var ex = Assert.Throws<DomainException>(() => TextValidations.Required(value, 10, "code", "Name"));
        Assert.Equal("code", ex.Code);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void Optional_Blank_ReturnsNull(string? value)
    {
        Assert.Null(TextValidations.Optional(value, 10, "code", "Phone"));
    }

    [Fact]
    public void Optional_TooLong_Throws()
    {
        Assert.Throws<DomainException>(() => TextValidations.Optional("12345678901", 10, "code", "Phone"));
    }
}
