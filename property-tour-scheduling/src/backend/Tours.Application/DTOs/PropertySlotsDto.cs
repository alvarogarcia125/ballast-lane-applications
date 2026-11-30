namespace Tours.Application.DTOs;

public sealed record PropertySlotsDto(int PropertyId, DateOnly Date, string TimeZone, IReadOnlyList<SlotDto> Slots);
