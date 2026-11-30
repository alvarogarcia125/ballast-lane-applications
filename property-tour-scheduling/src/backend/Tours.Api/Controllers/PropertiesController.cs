using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tours.Application.DTOs;
using Tours.Application.Services;

namespace Tours.Api.Controllers;

/// <summary>Public endpoints: anyone can browse properties and their open slots.</summary>
[ApiController]
[AllowAnonymous]
[Route("api/properties")]
[Produces("application/json")]
public sealed class PropertiesController(PropertyService properties, SlotService slots) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<PropertyDto>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<PropertyDto>> List(CancellationToken ct) => properties.ListActiveAsync(ct);

    /// <summary>Hourly slots for a local date (yyyy-MM-dd) in the office time zone.</summary>
    [HttpGet("{id:int}/slots")]
    [ProducesResponseType<PropertySlotsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<PropertySlotsDto> Slots(int id, [FromQuery] DateOnly date, CancellationToken ct) =>
        slots.GetAsync(id, date, ct);
}
