using Tours.Domain.Tours;

namespace Tours.Application.DTOs;

public sealed record ChangeStatusRequest
{
    public TourStatus? Status { get; init; }
}
