using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventStreamingService_V6._0.Models;

[Table("events")]
public class Event
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Required]
    [Column("userId")]
    public long UserId { get; set; }

    [Required]
    [Column("eventType")]
    [MaxLength(50)]
    public string EventType { get; set; } = string.Empty;

    [Column("productId")]
    public long? ProductId { get; set; }

    [Column("category")]
    [MaxLength(100)]
    public string? Category { get; set; }

    [Required]
    [Column("timestamp")]
    public DateTime Timestamp { get; set; }
}
