using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json.Serialization;
using System.Text.Json;
using Tours.Application.DTOs;
using Tours.Domain.Tours;

namespace Tours.Api.IntegrationTests;

public sealed class ToursEndpointsTests : IDisposable
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    private readonly ToursApiFactory _factory = new();
    private readonly HttpClient _client;

    public ToursEndpointsTests() => _client = _factory.CreateClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private static object NewTour(int localHour = 10, int propertyId = 1, string email = "pat@mail.com") => new
    {
        propertyId,
        prospectName = "Pat Prospect",
        prospectEmail = email,
        scheduledAt = ToursApiFactory.TomorrowAt(localHour),
        notes = "Ring twice",
    };

    private async Task<HttpClient> SignedInAsync(string email = "ana@x.com")
    {
        var (_, token) = await _factory.CreateAgentAsync(email);
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    private static async Task<TourDto> CreateAsync(HttpClient client, object body)
    {
        var response = await client.PostAsJsonAsync("/api/tours", body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<TourDto>(Json))!;
    }

    [Fact]
    public async Task Tours_WithoutToken_Returns401()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await _client.GetAsync("/api/tours")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await _client.PostAsJsonAsync("/api/tours", NewTour())).StatusCode);
    }

    [Fact]
    public async Task Properties_ArePublic()
    {
        var response = await _client.GetAsync("/api/properties");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Riverside Lofts", (await response.Content.ReadAsStringAsync()));
    }

    [Fact]
    public async Task Schedule_ReturnsCreatedWithLocation()
    {
        using var agent = await SignedInAsync();

        var response = await agent.PostAsJsonAsync("/api/tours", NewTour());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var tour = await response.Content.ReadFromJsonAsync<TourDto>(Json);
        Assert.Equal(TourStatus.Scheduled, tour!.Status);
        Assert.Equal(ToursApiFactory.TomorrowAt(10).UtcDateTime, tour.ScheduledAt);
    }

    [Fact]
    public async Task Schedule_DoubleBooking_Returns409_EvenAcrossAgents()
    {
        using var ana = await SignedInAsync("ana@x.com");
        using var bob = await SignedInAsync("bob@x.com");
        await CreateAsync(ana, NewTour());

        var response = await bob.PostAsJsonAsync("/api/tours", NewTour(email: "other@mail.com"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains(TourErrors.SlotTaken, (await response.Content.ReadAsStringAsync()));
    }

    [Theory]
    [InlineData(8)]
    [InlineData(18)]
    public async Task Schedule_OutsideBusinessHours_Returns400(int localHour)
    {
        using var agent = await SignedInAsync();

        var response = await agent.PostAsJsonAsync("/api/tours", NewTour(localHour));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(TourErrors.OutsideBusinessHours, (await response.Content.ReadAsStringAsync()));
    }

    [Fact]
    public async Task Schedule_MissingFields_Returns400ValidationProblem()
    {
        using var agent = await SignedInAsync();

        var response = await agent.PostAsJsonAsync("/api/tours", new { propertyId = 1 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("ProspectEmail", body);
        Assert.Contains("ScheduledAt", body);
    }

    [Fact]
    public async Task OtherAgentsTour_Returns404_ForReadUpdateStatusAndDelete()
    {
        using var ana = await SignedInAsync("ana@x.com");
        using var bob = await SignedInAsync("bob@x.com");
        var tour = await CreateAsync(ana, NewTour());

        Assert.Equal(HttpStatusCode.NotFound, (await bob.GetAsync($"/api/tours/{tour.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await bob.PutAsJsonAsync($"/api/tours/{tour.Id}", NewTour(12))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await bob.PatchAsJsonAsync($"/api/tours/{tour.Id}/status", new { status = "Cancelled" })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await bob.DeleteAsync($"/api/tours/{tour.Id}")).StatusCode);

        var bobsList = await bob.GetFromJsonAsync<List<TourDto>>("/api/tours", Json);
        Assert.Empty(bobsList!);
    }

    [Fact]
    public async Task List_IsOrderedByDate_AndFiltersByStatus()
    {
        using var agent = await SignedInAsync();
        await CreateAsync(agent, NewTour(15));
        var early = await CreateAsync(agent, NewTour(9, propertyId: 2));
        (await agent.PatchAsJsonAsync($"/api/tours/{early.Id}/status", new { status = "Completed" })).EnsureSuccessStatusCode();

        var all = await agent.GetFromJsonAsync<List<TourDto>>("/api/tours", Json);
        Assert.Equal(new[] { 14, 20 }, all!.Select(t => t.ScheduledAt.Hour)); // 09:00 and 15:00 Bogota in UTC

        var completed = await agent.GetFromJsonAsync<List<TourDto>>("/api/tours?status=Completed", Json);
        Assert.Equal(early.Id, Assert.Single(completed!).Id);
    }

    [Fact]
    public async Task Reschedule_ThenComplete_ThenEditIsRejected()
    {
        using var agent = await SignedInAsync();
        var tour = await CreateAsync(agent, NewTour());

        var updated = await agent.PutAsJsonAsync($"/api/tours/{tour.Id}", NewTour(16));
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal(ToursApiFactory.TomorrowAt(16).UtcDateTime, (await updated.Content.ReadFromJsonAsync<TourDto>(Json))!.ScheduledAt);

        Assert.Equal(HttpStatusCode.OK, (await agent.PatchAsJsonAsync($"/api/tours/{tour.Id}/status", new { status = "Completed" })).StatusCode);

        var locked = await agent.PutAsJsonAsync($"/api/tours/{tour.Id}", NewTour(11));
        Assert.Equal(HttpStatusCode.BadRequest, locked.StatusCode);
        Assert.Contains(TourErrors.Locked, (await locked.Content.ReadAsStringAsync()));

        var reopen = await agent.PatchAsJsonAsync($"/api/tours/{tour.Id}/status", new { status = "Scheduled" });
        Assert.Equal(HttpStatusCode.BadRequest, reopen.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesTheTour()
    {
        using var agent = await SignedInAsync();
        var tour = await CreateAsync(agent, NewTour());

        Assert.Equal(HttpStatusCode.NoContent, (await agent.DeleteAsync($"/api/tours/{tour.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await agent.GetAsync($"/api/tours/{tour.Id}")).StatusCode);
    }

    [Fact]
    public async Task Slots_ArePublic_AndReflectBookingsAndCancellations()
    {
        using var agent = await SignedInAsync();
        var tour = await CreateAsync(agent, NewTour(10));

        var slots = await _client.GetFromJsonAsync<PropertySlotsDto>("/api/properties/1/slots?date=2030-01-08", Json);
        Assert.Equal(9, slots!.Slots.Count);
        Assert.Equal(ToursApiFactory.TomorrowAt(10).UtcDateTime, slots.Slots.Single(s => !s.IsAvailable).StartsAt);

        (await agent.PatchAsJsonAsync($"/api/tours/{tour.Id}/status", new { status = "Cancelled" })).EnsureSuccessStatusCode();

        var after = await _client.GetFromJsonAsync<PropertySlotsDto>("/api/properties/1/slots?date=2030-01-08", Json);
        Assert.All(after!.Slots, s => Assert.True(s.IsAvailable));
    }

    [Fact]
    public async Task Slots_UnknownProperty_Returns404()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/api/properties/999/slots?date=2030-01-08")).StatusCode);
    }

    [Fact]
    public async Task Health_IsUp()
    {
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync("/health")).StatusCode);
    }
}
