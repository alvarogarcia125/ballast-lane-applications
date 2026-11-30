namespace Tours.Domain.Tours;

public static class TourErrors
{
    public const string NotFound = "tour.not_found";
    public const string InPast = "tour.in_past";
    public const string NotOnTheHour = "tour.not_on_the_hour";
    public const string OutsideBusinessHours = "tour.outside_business_hours";
    public const string Locked = "tour.locked";
    public const string InvalidTransition = "tour.invalid_status_transition";
    public const string SlotTaken = "tour.slot_taken";
    public const string PropertyInactive = "tour.property_inactive";
    public const string NotesTooLong = "tour.notes_too_long";
}
