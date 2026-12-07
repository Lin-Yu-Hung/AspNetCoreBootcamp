namespace Stage1_Lesson.Options;

public class BookingOptions
{
    public const string SectionName = "Booking";

    public int MaxHoursPerBooking { get; set; } = 4;
    public int CancelDeadlineHours { get; set; } = 24;
    public string WelcomeMessage { get; set; } = "";
}