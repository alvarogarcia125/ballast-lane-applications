using Tours.Domain.Helpers;
using Tours.Domain.Tours;
using static Tours.Domain.Tests.TestData;

namespace Tours.Domain.Tests.Tours;

public class BusinessHoursTests
{
    [Theory]
    [InlineData(9)]
    [InlineData(12)]
    [InlineData(17)]
    public void EnsureBookable_FutureSlotWithinHours_DoesNotThrow(int localHour)
    {
        Assert.Null(Record.Exception(() => Hours.EnsureBookable(TomorrowAt(localHour), Now)));
    }

    [Theory]
    [InlineData(8)]
    [InlineData(18)]
    [InlineData(22)]
    [InlineData(0)]
    public void EnsureBookable_OutsideHours_Throws(int localHour)
    {
        var ex = Assert.Throws<DomainException>(() => Hours.EnsureBookable(TomorrowAt(localHour), Now));
        Assert.Equal(TourErrors.OutsideBusinessHours, ex.Code);
    }

    [Fact]
    public void EnsureBookable_InThePast_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => Hours.EnsureBookable(Now.AddHours(-1), Now));
        Assert.Equal(TourErrors.InPast, ex.Code);
    }

    [Fact]
    public void EnsureBookable_RightNow_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => Hours.EnsureBookable(Now, Now));
        Assert.Equal(TourErrors.InPast, ex.Code);
    }

    [Fact]
    public void EnsureBookable_NotOnTheHour_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => Hours.EnsureBookable(TomorrowAt(10, 30), Now));
        Assert.Equal(TourErrors.NotOnTheHour, ex.Code);
    }

    [Fact]
    public void EnsureBookable_NonUtc_ThrowsArgumentException()
    {
        var local = DateTime.SpecifyKind(TomorrowAt(10), DateTimeKind.Local);
        Assert.Throws<ArgumentException>(() => Hours.EnsureBookable(local, Now));
    }

    [Fact]
    public void SlotsFor_ReturnsNineHourlySlotsFrom9To17Local()
    {
        var slots = Hours.SlotsFor(new DateOnly(2030, 1, 8));

        Assert.Equal(9, slots.Count);
        Assert.Equal(TomorrowAt(9), slots[0]);
        Assert.Equal(TomorrowAt(17), slots[^1]);
        Assert.All(slots, s => Assert.True(s.Kind == DateTimeKind.Utc));
    }

    [Fact]
    public void Constructor_ClosingBeforeOpening_Throws()
    {
        Assert.Throws<ArgumentException>(() => new BusinessHours(Bogota, new TimeOnly(18, 0), new TimeOnly(9, 0)));
    }
}
