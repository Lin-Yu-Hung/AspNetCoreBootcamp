using System.ComponentModel.DataAnnotations;

namespace Stage2_Lesson.Dtos;

public class CreateZoneRequest
{
    [Required, StringLength(50)]
    public string Name { get; init; } = "";

    [Range(0.01, 1000000)]
    public decimal Price { get; init; }

    [Range(1, 100000)]
    public int TotalQty { get; init; }
}