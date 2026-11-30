using NSubstitute;
using Tours.Application.Interfaces;
using Tours.Application.Exceptions;
using Tours.Application.Services;
using static Tours.Application.Tests.TestData;

namespace Tours.Application.Tests;

public class SlotServiceTests
{
    private readonly ITourRepository _tours = Substitute.For<ITourRepository>();
    private readonly IPropertyRepository _properties = Substitute.For<IPropertyRepository>();
    private readonly SlotService _sut;

    public SlotServiceTests()
    {
        _properties.GetAsync(10, Arg.Any<CancellationToken>()).Returns(NewProperty());
        _tours.GetBookedStartsAsync(10, Arg.Any<DateTime>(), Arg.Any<DateTime>(), Arg.Any<CancellationToken>())
            .Returns([TomorrowAt(11), TomorrowAt(15)]);
        _sut = new SlotService(_tours, _properties, Hours, Clock());
    }

    [Fact]
    public async Task GetAsync_MarksBookedSlotsUnavailable()
    {
        var result = await _sut.GetAsync(10, new DateOnly(2030, 1, 8), CancellationToken.None);

        Assert.Equal(9, result.Slots.Count);
        Assert.Equal(new[] { TomorrowAt(11), TomorrowAt(15) }, result.Slots.Where(s => !s.IsAvailable).Select(s => s.StartsAt));
        Assert.Equal(Bogota.Id, result.TimeZone);
    }

    [Fact]
    public async Task GetAsync_QueriesTheWholeLocalDay()
    {
        await _sut.GetAsync(10, new DateOnly(2030, 1, 8), CancellationToken.None);

        await _tours.Received(1).GetBookedStartsAsync(10, TomorrowAt(9), TomorrowAt(18), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetAsync_Today_PastSlotsAreUnavailable()
    {
        // Now is 08:00 local on 2030-01-07, so every slot today is still ahead...
        var today = await _sut.GetAsync(10, new DateOnly(2030, 1, 7), CancellationToken.None);
        Assert.All(today.Slots, s => Assert.True(s.IsAvailable));

        // ...and every slot yesterday is in the past.
        var yesterday = await _sut.GetAsync(10, new DateOnly(2030, 1, 6), CancellationToken.None);
        Assert.All(yesterday.Slots, s => Assert.True(!s.IsAvailable));
    }

    [Fact]
    public async Task GetAsync_InactiveProperty_ThrowsNotFound()
    {
        _properties.GetAsync(11, Arg.Any<CancellationToken>()).Returns(NewProperty(11, isActive: false));
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetAsync(11, new DateOnly(2030, 1, 8), CancellationToken.None));
    }
}
