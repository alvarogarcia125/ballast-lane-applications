using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tours.Application.DTOs;
using Tours.Application.Services;
using Tours.Domain.Tours;
using Tours.Infrastructure.Web;

namespace Tours.Api.Controllers;

/// <summary>The signed-in agent's tours. Another agent's tour always answers 404.</summary>
[ApiController]
[Authorize]
[Route("api/tours")]
[Produces("application/json")]
public sealed class ToursController(TourService tours) : ControllerBase
{
    /// <summary>Lists my tours ordered by date, optionally filtered by status.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TourDto>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<TourDto>> List([FromQuery] TourStatus? status, CancellationToken ct) =>
        tours.ListAsync(User.GetAgentId(), status, ct);

    [HttpGet("{id:int}", Name = "GetTour")]
    [ProducesResponseType<TourDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<TourDto> Get(int id, CancellationToken ct) => tours.GetAsync(User.GetAgentId(), id, ct);

    /// <summary>Schedules a tour; the prospect is matched by email or created.</summary>
    [HttpPost]
    [ProducesResponseType<TourDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TourDto>> Schedule(TourRequest request, CancellationToken ct)
    {
        var tour = await tours.ScheduleAsync(User.GetAgentId(), request, ct);
        return CreatedAtRoute("GetTour", new { id = tour.Id }, tour);
    }

    /// <summary>Reschedules or edits a scheduled tour. Same rules as scheduling.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<TourDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<TourDto> Update(int id, TourRequest request, CancellationToken ct) =>
        tours.UpdateAsync(User.GetAgentId(), id, request, ct);

    /// <summary>Marks a tour Completed or Cancelled. Final tours are locked.</summary>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType<TourDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<TourDto> ChangeStatus(int id, ChangeStatusRequest request, CancellationToken ct) =>
        tours.ChangeStatusAsync(User.GetAgentId(), id, request, ct);

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await tours.DeleteAsync(User.GetAgentId(), id, ct);
        return NoContent();
    }
}
