namespace Stage2_Lesson.Entities;

public class Order
{
    public int Id { get; set; }
    public string BuyerEmail { get; set; } = "";
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; }

    public int TicketZoneId { get; set; }                 // FK：ticket_zone_id
    public TicketZone TicketZone { get; set; } = null!;   // 導覽屬性：這筆訂單買的是哪個票區
}
