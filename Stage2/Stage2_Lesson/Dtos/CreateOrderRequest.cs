using System.ComponentModel.DataAnnotations;

namespace Stage2_Lesson.Dtos;

public record CreateOrderRequest
{
    [Required]
    public int? TicketZoneId { get; init; }

    [Required, EmailAddress]
    public string BuyerEmail { get; init; } = "";

    [Required, Range(1, 4)]
    public int? Quantity { get; init; }
}
