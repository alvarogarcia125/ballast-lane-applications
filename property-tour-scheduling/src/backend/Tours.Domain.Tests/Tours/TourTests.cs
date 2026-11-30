using Tours.Domain.Helpers;
using Tours.Domain.Tours;
using static Tours.Domain.Tests.TestData;

namespace Tours.Domain.Tests.Tours;

public class TourTests
{
    [Fact]
    public void Schedule_ValidInput_CreatesScheduledTour()
    {
        var property = NewProperty();
        var prospect = NewProspect();

        var tour = new Tour(1, property, prospect, TomorrowAt(10), "  Bring keys  ", Hours, Now);

        Assert.Equal(1, tour.AgentId);
        Assert.Equal(property, tour.Property);
        Assert.Equal(10, tour.PropertyId);
        Assert.Equal(prospect, tour.Prospect);
        Assert.Equal(TourStatus.Scheduled, tour.Status);
        Assert.Equal(TomorrowAt(10), tour.ScheduledAt);
        Assert.Equal("Bring keys", tour.Notes);
        Assert.Equal(Now, tour.CreatedAt);
        Assert.Equal(Now, tour.UpdatedAt);
    }

    [Fact]
    public void Schedule_BlankNotes_StoresNull()
    {
        Assert.Null(new Tour(1, NewProperty(), NewProspect(), TomorrowAt(10), "   ", Hours, Now).Notes);
    }

    [Fact]
    public void Schedule_NotesTooLong_Throws()
    {
        var notes = new string('x', Tour.NotesMaxLength + 1);
        var ex = Assert.Throws<DomainException>(() => new Tour(1, NewProperty(), NewProspect(), TomorrowAt(10), notes, Hours, Now));
        Assert.Equal(TourErrors.NotesTooLong, ex.Code);
    }

    [Fact]
    public void Schedule_InThePast_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => new Tour(1, NewProperty(), NewProspect(), Now.AddDays(-1), null, Hours, Now));
        Assert.Equal(TourErrors.InPast, ex.Code);
    }

    [Fact]
    public void Schedule_AfterHours_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => new Tour(1, NewProperty(), NewProspect(), TomorrowAt(19), null, Hours, Now));
        Assert.Equal(TourErrors.OutsideBusinessHours, ex.Code);
    }

    [Fact]
    public void Schedule_InactiveProperty_Throws()
    {
        var ex = Assert.Throws<DomainException>(
            () => new Tour(1, NewProperty(isActive: false), NewProspect(), TomorrowAt(10), null, Hours, Now));
        Assert.Equal(TourErrors.PropertyInactive, ex.Code);
    }

    [Fact]
    public void Schedule_ProspectOfAnotherAgent_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => new Tour(1, NewProperty(), NewProspect(agentId: 2), TomorrowAt(10), null, Hours, Now));
    }

    [Fact]
    public void Reschedule_ScheduledTour_UpdatesFields()
    {
        var tour = ScheduledTour();
        var later = Now.AddMinutes(5);

        var otherProspect = NewProspect(email: "other@mail.com");

        tour.Reschedule(NewProperty(11), otherProspect, TomorrowAt(15), "New notes", Hours, later);

        Assert.Equal(11, tour.PropertyId);
        Assert.Equal(otherProspect, tour.Prospect);
        Assert.Equal(TomorrowAt(15), tour.ScheduledAt);
        Assert.Equal("New notes", tour.Notes);
        Assert.Equal(later, tour.UpdatedAt);
        Assert.Equal(Now, tour.CreatedAt);
    }

    [Fact]
    public void Reschedule_AppliesSchedulingRules()
    {
        var tour = ScheduledTour();
        var ex = Assert.Throws<DomainException>(() => tour.Reschedule(NewProperty(), NewProspect(), TomorrowAt(7), null, Hours, Now));
        Assert.Equal(TourErrors.OutsideBusinessHours, ex.Code);
    }

    [Theory]
    [InlineData(TourStatus.Completed)]
    [InlineData(TourStatus.Cancelled)]
    public void Reschedule_FinalTour_Throws(TourStatus finalStatus)
    {
        var tour = ScheduledTour();
        tour.MoveTo(finalStatus, Now);

        var ex = Assert.Throws<DomainException>(() => tour.Reschedule(NewProperty(), NewProspect(), TomorrowAt(15), null, Hours, Now));
        Assert.Equal(TourErrors.Locked, ex.Code);
    }

    [Fact]
    public void MoveTo_Completed_MovesScheduledTourToCompleted()
    {
        var tour = ScheduledTour();
        var later = Now.AddHours(1);

        tour.MoveTo(TourStatus.Completed, later);

        Assert.Equal(TourStatus.Completed, tour.Status);
        Assert.Equal(later, tour.UpdatedAt);
    }

    [Fact]
    public void MoveTo_Cancelled_MovesScheduledTourToCancelled()
    {
        var tour = ScheduledTour();
        tour.MoveTo(TourStatus.Cancelled, Now);
        Assert.Equal(TourStatus.Cancelled, tour.Status);
    }

    [Theory]
    [InlineData(TourStatus.Completed, TourStatus.Cancelled)]
    [InlineData(TourStatus.Cancelled, TourStatus.Completed)]
    [InlineData(TourStatus.Completed, TourStatus.Scheduled)]
    [InlineData(TourStatus.Cancelled, TourStatus.Scheduled)]
    public void MoveTo_FromFinalStatus_Throws(TourStatus final, TourStatus target)
    {
        var tour = ScheduledTour();
        tour.MoveTo(final, Now);

        var ex = Assert.Throws<DomainException>(() => tour.MoveTo(target, Now));
        Assert.Equal(TourErrors.Locked, ex.Code);
        Assert.Equal(final, tour.Status);
    }

    [Fact]
    public void MoveTo_SameStatus_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => ScheduledTour().MoveTo(TourStatus.Scheduled, Now));
        Assert.Equal(TourErrors.InvalidTransition, ex.Code);
    }

    [Fact]
    public void MoveTo_UndefinedStatus_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => ScheduledTour().MoveTo((TourStatus)99, Now));
        Assert.Equal(TourErrors.InvalidTransition, ex.Code);
    }

    [Theory]
    [InlineData(TourStatus.Scheduled, false)]
    [InlineData(TourStatus.Completed, true)]
    [InlineData(TourStatus.Cancelled, true)]
    public void IsFinal_MatchesLookupSeed(TourStatus status, bool expected)
    {
        Assert.Equal(expected, status.IsFinal());
    }
}
