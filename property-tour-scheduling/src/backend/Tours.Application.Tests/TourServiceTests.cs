using FluentValidation;
using NSubstitute;
using Tours.Application.Interfaces;
using Tours.Application.Exceptions;
using Tours.Application.DTOs;
using Tours.Application.Services;
using Tours.Application.Validation;
using Tours.Domain.Helpers;
using Tours.Domain.Prospects;
using Tours.Domain.Tours;
using static Tours.Application.Tests.TestData;

namespace Tours.Application.Tests;

public class TourServiceTests
{
    private readonly ITourRepository _tours = Substitute.For<ITourRepository>();
    private readonly IPropertyRepository _properties = Substitute.For<IPropertyRepository>();
    private readonly IProspectRepository _prospects = Substitute.For<IProspectRepository>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();
    private readonly TourService _sut;

    public TourServiceTests()
    {
        _properties.GetAsync(10, Arg.Any<CancellationToken>()).Returns(NewProperty());
        _sut = new TourService(_tours, _properties, _prospects, _uow, Hours, Clock(), new TourRequestValidator(), new ChangeStatusRequestValidator());
    }

    private static TourRequest Request(int localHour = 10, int propertyId = 10, string email = "pat@mail.com") => new()
    {
        PropertyId = propertyId,
        ProspectName = "Pat Prospect",
        ProspectEmail = email,
        ProspectPhone = "555-0100",
        ScheduledAt = new DateTimeOffset(2030, 1, 8, localHour, 0, 0, TimeSpan.FromHours(-5)),
        Notes = "Ring twice",
    };

    [Fact]
    public async Task ScheduleAsync_NewProspect_CreatesProspectAndTour()
    {
        var result = await _sut.ScheduleAsync(AgentId, Request(), CancellationToken.None);

        _prospects.Received(1).Add(Arg.Is<Prospect>(p => p.Email == "pat@mail.com" && p.AgentId == AgentId));
        _tours.Received(1).Add(Arg.Any<Tour>());
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        Assert.Equal(TomorrowAt(10), result.ScheduledAt);
        Assert.Equal(TourStatus.Scheduled, result.Status);
        Assert.Equal("555-0100", result.ProspectPhone);
        Assert.Equal("Property 10", result.PropertyName);
    }

    [Fact]
    public async Task ScheduleAsync_KnownProspect_ReusesAndUpdatesIt()
    {
        var existing = NewProspect();
        _prospects.FindByEmailAsync(AgentId, "pat@mail.com", Arg.Any<CancellationToken>()).Returns(existing);

        var result = await _sut.ScheduleAsync(AgentId, Request(email: " PAT@mail.com "), CancellationToken.None);

        _prospects.DidNotReceive().Add(Arg.Any<Prospect>());
        Assert.Equal("555-0100", existing.Phone);
        Assert.Equal("pat@mail.com", result.ProspectEmail);
    }

    [Fact]
    public async Task ScheduleAsync_SlotTaken_ThrowsConflictAndSavesNothing()
    {
        _tours.IsSlotTakenAsync(10, TomorrowAt(10), null, Arg.Any<CancellationToken>()).Returns(true);

        var ex = await Assert.ThrowsAsync<ConflictException>(() => _sut.ScheduleAsync(AgentId, Request(), CancellationToken.None));

        Assert.Equal(TourErrors.SlotTaken, ex.Code);
        _tours.DidNotReceive().Add(Arg.Any<Tour>());
        await _uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ScheduleAsync_AfterHours_ThrowsDomainException()
    {
        var ex = await Assert.ThrowsAsync<DomainException>(() => _sut.ScheduleAsync(AgentId, Request(localHour: 18), CancellationToken.None));
        Assert.Equal(TourErrors.OutsideBusinessHours, ex.Code);
    }

    [Fact]
    public async Task ScheduleAsync_InvalidRequest_ThrowsValidationAndTouchesNothing()
    {
        var ex = await Assert.ThrowsAsync<ValidationException>(
            () => _sut.ScheduleAsync(AgentId, Request() with { ProspectEmail = "nope", ScheduledAt = null }, CancellationToken.None));

        Assert.Equivalent(new[] { "ProspectEmail", "ScheduledAt" }, ex.Errors.Select(e => e.PropertyName).Distinct());
        await _properties.DidNotReceive().GetAsync(Arg.Any<int>(), Arg.Any<CancellationToken>());
        _tours.DidNotReceive().Add(Arg.Any<Tour>());
    }

    [Fact]
    public async Task ScheduleAsync_UnknownProperty_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.ScheduleAsync(AgentId, Request(propertyId: 99), CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_TourOfAnotherAgent_ThrowsNotFound()
    {
        // The repository filters by agent, so another agent's tour comes back as null.
        _tours.GetForAgentAsync(5, AgentId, Arg.Any<CancellationToken>()).Returns((Tour?)null);

        var ex = await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetAsync(AgentId, 5, CancellationToken.None));
        Assert.Equal(TourErrors.NotFound, ex.Code);
    }

    [Fact]
    public async Task ListAsync_PassesStatusFilterAndMaps()
    {
        _tours.ListForAgentAsync(AgentId, TourStatus.Scheduled, Arg.Any<CancellationToken>()).Returns([NewTour(9), NewTour(11)]);

        var result = await _sut.ListAsync(AgentId, TourStatus.Scheduled, CancellationToken.None);

        Assert.Equal(new[] { TomorrowAt(9), TomorrowAt(11) }, result.Select(t => t.ScheduledAt));
    }

    [Fact]
    public async Task UpdateAsync_ExcludesItselfFromSlotCheck()
    {
        var tour = NewTour();
        _tours.GetForAgentAsync(5, AgentId, Arg.Any<CancellationToken>()).Returns(tour);

        var result = await _sut.UpdateAsync(AgentId, 5, Request(localHour: 14), CancellationToken.None);

        await _tours.Received(1).IsSlotTakenAsync(10, TomorrowAt(14), tour.Id, Arg.Any<CancellationToken>());
        Assert.Equal(TomorrowAt(14), result.ScheduledAt);
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_CancelledTour_ThrowsLocked()
    {
        var tour = NewTour();
        tour.MoveTo(TourStatus.Cancelled, Now);
        _tours.GetForAgentAsync(5, AgentId, Arg.Any<CancellationToken>()).Returns(tour);

        var ex = await Assert.ThrowsAsync<DomainException>(() => _sut.UpdateAsync(AgentId, 5, Request(), CancellationToken.None));

        Assert.Equal(TourErrors.Locked, ex.Code);
        await _uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeStatusAsync_Completes()
    {
        var tour = NewTour();
        _tours.GetForAgentAsync(5, AgentId, Arg.Any<CancellationToken>()).Returns(tour);

        var result = await _sut.ChangeStatusAsync(AgentId, 5, new ChangeStatusRequest { Status = TourStatus.Completed }, CancellationToken.None);

        Assert.Equal(TourStatus.Completed, result.Status);
        Assert.True(result.IsFinal);
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_OwnTour_RemovesIt()
    {
        var tour = NewTour();
        _tours.GetForAgentAsync(5, AgentId, Arg.Any<CancellationToken>()).Returns(tour);

        await _sut.DeleteAsync(AgentId, 5, CancellationToken.None);

        _tours.Received(1).Remove(tour);
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_OtherAgentsTour_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.DeleteAsync(AgentId, 5, CancellationToken.None));
        _tours.DidNotReceive().Remove(Arg.Any<Tour>());
    }
}
