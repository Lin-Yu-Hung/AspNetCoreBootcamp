using System.ComponentModel.DataAnnotations;

namespace Stage2_Homework.Dtos;

public class CreateShowRequest
{
    [Required, StringLength(100)]
    public string Title { get; init; } = "";

    [Required]
    public DateTime? StartTime { get; init; }

    [Required, Range(0.01, 100000)]
    public decimal TicketPrice { get; init; }
}
