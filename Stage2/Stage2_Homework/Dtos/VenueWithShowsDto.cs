namespace Stage2_Homework.Dtos;

public record VenueWithShowsDto(int Id, string Name, string City, List<ShowDto> Shows);
