namespace Stage1_Lesson.Services;

public interface IBookingService
{
    Task<string> BookAsync(string roomType, int hours, string email);
}