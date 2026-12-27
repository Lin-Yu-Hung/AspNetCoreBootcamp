namespace Stage2_Homework.Entities;

public class Show
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateTime StartTime { get; set; }
    public decimal TicketPrice { get; set; }
    public int VenueId { get; set; }
    public int RemainingQty { get; set; }
    public Venue Venue { get; set; } = null!;  // 導覽屬性：這個 show 對應到哪個場地

}
