namespace Stage1_Homework.Models;

// 訂單 Response DTO（詳見作業規格 A）
public record OrderDto(int Id, string ZoneCode, int Quantity, string Email, DateTime CreatedAt, DateTime PaymentDeadline);
