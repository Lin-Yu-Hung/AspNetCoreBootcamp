namespace Stage1_Homework.Models;

// 票區的「內部資料」：只在 OrderService 裡使用，不直接回傳給前端（回傳要轉成 ZoneDto）
// 到階段二會變成資料表對應的 Entity
public class Zone
{
    public string Code { get; init; } = string.Empty;
    public int Remaining { get; set; }
}
