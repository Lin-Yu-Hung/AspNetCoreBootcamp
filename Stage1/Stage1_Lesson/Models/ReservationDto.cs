namespace Stage1_Lesson.Models;

public record ReservationDto(int Id, string RoomName, int Guests, string ContactEmail, DateTime CreatedAt);