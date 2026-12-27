namespace Stage2_Homework.Entities;

public class Order
{
    public int Id { get; set; }
    public int ShowId { get; set; }
    public string BuyerEmail { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public int Quantity { get; set; }
    public Show Show { get; set; } = null!;  // 導覽屬性：這個 show 對應到哪個場地
}
