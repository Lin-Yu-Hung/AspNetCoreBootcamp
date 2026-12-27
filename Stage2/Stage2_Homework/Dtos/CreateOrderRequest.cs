using System.ComponentModel.DataAnnotations;

namespace Stage2_Homework.Dtos;

public class CreateOrderRequest
{
    [Required]
    public int? ShowId { get; init; }
    [Required, EmailAddress, MaxLength(100)]
    public string BuyerEmail { get; init; } = "";
    [Required, Range(1, 4)]
    public int? Quantity { get; init; }
}
