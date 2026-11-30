using Tours.Domain.Helpers;
using Tours.Domain.Properties;
using Tours.Domain.Prospects;

namespace Tours.Domain.Tours;

public class Tour
{
    public const int NotesMaxLength = 1000;

    private Tour()
    {
    }

    public int Id { get; private set; }

    public int AgentId { get; private set; }

    public int PropertyId { get; private set; }

    public Property? Property { get; private set; }

    public int ProspectId { get; private set; }

    public Prospect? Prospect { get; private set; }

    public TourStatus Status { get; private set; }

    /// <summary>Start of the one-hour tour, in UTC.</summary>
    public DateTime ScheduledAt { get; private set; }

    public string? Notes { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    /// <summary>Schedules a new tour. Applies the scheduling rules (future, on the hour, business hours).</summary>
    public Tour(
        int agentId,
        Property property,
        Prospect prospect,
        DateTime scheduledAtUtc,
        string? notes,
        BusinessHours hours,
        DateTime nowUtc)
    {
        EnsureCanBeToured(property, prospect, agentId);
        hours.EnsureBookable(scheduledAtUtc, nowUtc);

        AgentId = agentId;
        Property = property;
        PropertyId = property.Id;
        Prospect = prospect;
        ProspectId = prospect.Id;
        Status = TourStatus.Scheduled;
        ScheduledAt = scheduledAtUtc;
        Notes = NormalizeNotes(notes);
        CreatedAt = nowUtc;
        UpdatedAt = nowUtc;
    }

    /// <summary>Edits a scheduled tour. The same scheduling rules apply as when it was created.</summary>
    public void Reschedule(
        Property property,
        Prospect prospect,
        DateTime scheduledAtUtc,
        string? notes,
        BusinessHours hours,
        DateTime nowUtc)
    {
        EnsureNotLocked();
        EnsureCanBeToured(property, prospect, AgentId);
        hours.EnsureBookable(scheduledAtUtc, nowUtc);

        Property = property;
        PropertyId = property.Id;
        Prospect = prospect;
        ProspectId = prospect.Id;
        ScheduledAt = scheduledAtUtc;
        Notes = NormalizeNotes(notes);
        UpdatedAt = nowUtc;
    }

    /// <summary>Status only moves forward: Scheduled to Completed or Cancelled. Final statuses are locked.</summary>
    public void MoveTo(TourStatus target, DateTime nowUtc)
    {
        EnsureNotLocked();
        if (target == Status || !Enum.IsDefined(target))
        {
            throw new DomainException(
                TourErrors.InvalidTransition,
                $"A tour cannot move from {Status} to {target}.");
        }

        Status = target;
        UpdatedAt = nowUtc;
    }

    private static void EnsureCanBeToured(Property property, Prospect prospect, int agentId)
    {
        if (!property.IsActive)
        {
            throw new DomainException(TourErrors.PropertyInactive, "This property is not available for tours.");
        }

        if (prospect.AgentId != agentId)
        {
            throw new ArgumentException("The prospect belongs to another agent.", nameof(prospect));
        }
    }

    private void EnsureNotLocked()
    {
        if (Status.IsFinal())
        {
            throw new DomainException(TourErrors.Locked, $"A {Status.ToString().ToLowerInvariant()} tour can no longer be changed.");
        }
    }

    private static string? NormalizeNotes(string? notes) =>
        TextValidations.Optional(notes, NotesMaxLength, TourErrors.NotesTooLong, "Notes");
}
