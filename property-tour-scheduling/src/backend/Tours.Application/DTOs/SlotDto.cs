namespace Tours.Application.DTOs;

public sealed record SlotDto(DateTime StartsAt, DateTime EndsAt, bool IsAvailable);
