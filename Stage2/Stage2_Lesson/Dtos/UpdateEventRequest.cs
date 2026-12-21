using System.ComponentModel.DataAnnotations;

namespace Stage2_Lesson.Dtos;

public class UpdateEventRequest
{
    [Required, StringLength(100)]
    public string Title { get; init; } = "";

    [Required]
    public DateTime? StartTime { get; init; }
}