namespace Stage1_Homework.Options;

public class TicketingOptions
{
    public const string SectionName = "Ticketing";

    public string EventName { get; set; } = "";
    public int MaxTicketsPerOrder { get; set; } = 2;
    public int PaymentDeadlineMinutes { get; set; } = 15;
}