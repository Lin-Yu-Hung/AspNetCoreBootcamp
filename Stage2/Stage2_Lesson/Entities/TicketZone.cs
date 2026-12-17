namespace Stage2_Lesson.Entities;

public class TicketZone
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int TotalQty { get; set; }
    public int RemainingQty { get; set; }

    public int EventId { get; set; }       // FK：對應資料表的 event_id 欄位
    public Event Event { get; set; } = null!;   // 導覽屬性：這個票區屬於哪個活動
}