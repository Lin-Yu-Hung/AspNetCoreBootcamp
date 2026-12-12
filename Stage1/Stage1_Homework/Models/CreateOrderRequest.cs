using System.ComponentModel.DataAnnotations;

namespace Stage1_Homework.Models;

// 下單 Request DTO：屬性寫法 + 驗證 Attribute（詳見作業規格 A）
public record CreateOrderRequest
{
    [Required(ErrorMessage = "票區必填")]
    public string ZoneCode { get; init; } = string.Empty;

    [Required(ErrorMessage = "購買張數必填")]
    [Range(1, 4, ErrorMessage = "購買張數必須介於 1～4 張")]
    public int? Quantity { get; init; }

    [Required(ErrorMessage = "Email 必填")]
    [EmailAddress(ErrorMessage = "Email 格式不正確")]
    public string Email { get; init; } = string.Empty;
}
