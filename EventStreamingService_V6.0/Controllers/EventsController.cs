using EventStreamingService_V6._0.Dtos;
using EventStreamingService_V6._0.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventStreamingService_V6._0.Controllers;

[ApiController]
[Authorize]
[Route("events")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateEvents([FromBody] object eventData)
    {
        try
        {
            List<DTOS.EventDto> events;

            // Check if it's a single event or batch
            if (eventData is System.Text.Json.JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == System.Text.Json.JsonValueKind.Array)
                {
                    events = System.Text.Json.JsonSerializer.Deserialize<List<DTOS.EventDto>>(jsonElement.GetRawText()) ?? new List<DTOS.EventDto>();
                }
                else
                {
                    var singleEvent = System.Text.Json.JsonSerializer.Deserialize<DTOS.EventDto>(jsonElement.GetRawText());
                    events = singleEvent != null ? new List<DTOS.EventDto> { singleEvent } : new List<DTOS.EventDto>();
                }
            }
            else
            {
                return BadRequest(new { message = "Invalid event data format" });
            }

            if (!events.Any())
            {
                return BadRequest(new { message = "No events provided" });
            }

            // event types
            var validEventTypes = new[] { "VIEW", "ADD_TO_CART", "PURCHASE" };
            foreach (var evt in events)
            {
                if (!validEventTypes.Contains(evt.EventType))
                {
                    return BadRequest(new { message = $"invalid event type" });
                }
            }

            var result = await _eventService.CreateEvents(events);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "error creating events", error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetEvents(
        [FromQuery] long? userId,
        [FromQuery] string? eventType,
        [FromQuery] string? category,
        [FromQuery] long? productId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        try
        {
            var result = await _eventService.GetEvents(userId, eventType, category, productId, from, to);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "error retrieving events", error = ex.Message });
        }
    }

    [HttpGet("recent")]
    public async Task<IActionResult> GetRecentEvents()
    {
        try
        {
            var result = await _eventService.GetRecentEvents(20);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "error retrieving recent events", error = ex.Message });
        }
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetEventSummary([FromQuery] string? category)
    {
        try
        {
            var result = await _eventService.GetEventSummary(category);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "error generating event summary", error = ex.Message });
        }
    }
}
