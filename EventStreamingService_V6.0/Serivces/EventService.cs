using EventStreamingService_V6._0.Data;
using EventStreamingService_V6._0.Dtos;
using EventStreamingService_V6._0.Models;
using Microsoft.EntityFrameworkCore;

namespace EventStreamingService_V6._0.Services;

public interface IEventService
{
    Task<List<DTOS.EventResponse>> CreateEvents(List<DTOS.EventDto> eventDtos);
    Task<List<DTOS.EventResponse>> GetEvents(long? userId, string? eventType, string? category, long? productId, DateTime? from, DateTime? to);
    Task<List<DTOS.EventResponse>> GetRecentEvents(int count = 20);
    Task<DTOS.EventSummaryResponse> GetEventSummary(string? category);
}

public class EventService : IEventService
{
    private readonly ApplicationDbContext _context;

    public EventService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<DTOS.EventResponse>> CreateEvents(List<DTOS.EventDto> eventDtos)
    {
        var events = eventDtos.Select(dto => new Event
        {
            UserId = dto.UserId,
            EventType = dto.EventType,
            ProductId = dto.ProductId,
            Category = dto.Category,
            Timestamp = dto.Timestamp ?? DateTime.UtcNow
        }).ToList();

        await _context.Events.AddRangeAsync(events);
        await _context.SaveChangesAsync();


        return events.Select(e => MapToResponse(e)).ToList();
    }

    public async Task<List<DTOS.EventResponse>> GetEvents(long? userId, string? eventType, string? category, long? productId, DateTime? from, DateTime? to)
    {

        var query = _context.Events.AsQueryable();
        var filteredDb = await ApplyFilters(query, userId, eventType, category, productId, from, to).ToListAsync();

        return filteredDb.Select(e => MapToResponse(e)).ToList();
    }

    public Task<List<DTOS.EventResponse>> GetRecentEvents(int count = 20)
    {
        var recentEvents = _context.Events.OrderByDescending(e => e.Id).Take(20);
        return Task.FromResult(recentEvents.Select(e => MapToResponse(e)).ToList());
    }

    public async Task<DTOS.EventSummaryResponse> GetEventSummary(string? category)
    {
        var events = _context.Events.ToList();

        var summary = events
            .GroupBy(e => e.EventType)
            .ToDictionary(g => g.Key, g => g.Count());
        var summaryResult = await Task.FromResult(summary);

        var eventResponse = new DTOS.EventSummaryResponse()
        {
            Summary = summaryResult
        };
        
        return eventResponse;
    }

    private IQueryable<Event> ApplyFilters(IQueryable<Event> query, long? userId, string? eventType, string? category, long? productId, DateTime? from, DateTime? to)
    {
        if (userId.HasValue)
            query = query.Where(e => e.UserId == userId.Value);

        if (!string.IsNullOrEmpty(eventType))
            query = query.Where(e => e.EventType == eventType);

        if (!string.IsNullOrEmpty(category))
            query = query.Where(e => e.Category == category);

        if (productId.HasValue)
            query = query.Where(e => e.ProductId == productId.Value);

        if (from.HasValue)
            query = query.Where(e => e.Timestamp >= from.Value);

        if (to.HasValue)
            query = query.Where(e => e.Timestamp <= to.Value);

        return query.OrderByDescending(e => e.Timestamp);
    }

    private DTOS.EventResponse MapToResponse(Event e)
    {
        return new DTOS.EventResponse
        {
            Id = e.Id,
            UserId = e.UserId,
            EventType = e.EventType,
            ProductId = e.ProductId,
            Category = e.Category,
            Timestamp = e.Timestamp
        };
    }
}
