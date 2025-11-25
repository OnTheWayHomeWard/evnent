using System.ComponentModel.DataAnnotations;

namespace EventStreamingService_V6._0.Dtos;

public class DTOS
{
    public class EventResponse
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string EventType { get; set; } = string.Empty;
        public long? ProductId { get; set; }
        public string? Category { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class EventSummaryResponse
    {
        public Dictionary<string, int> Summary { get; set; } = new();
    }

    public class LoginRequest
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
    
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
    }
    
    public class EventDto
    {
        [Required]
        public long UserId { get; set; }

        [Required]
        public string EventType { get; set; } = string.Empty;

        public long? ProductId { get; set; }

        public string? Category { get; set; }

        public DateTime? Timestamp { get; set; }
    }

}