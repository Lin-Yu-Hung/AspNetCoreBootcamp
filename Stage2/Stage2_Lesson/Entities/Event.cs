namespace Stage2_Lesson.Entities;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateTime StartTime { get; set; }

    public List<TicketZone> TicketZones { get; set; } = new();  // 導覽屬性：這個活動的所有票區
}