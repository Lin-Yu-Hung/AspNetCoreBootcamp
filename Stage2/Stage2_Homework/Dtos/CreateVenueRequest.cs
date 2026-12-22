using System.ComponentModel.DataAnnotations;

namespace Stage2_Homework.Dtos;

public class CreateVenueRequest
{
    [Required, StringLength(50)]
    public string Name { get; init; } = "";

    [Required, StringLength(20)]
    public string City { get; init; } = "";
}
