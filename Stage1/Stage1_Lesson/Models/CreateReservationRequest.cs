using System.ComponentModel.DataAnnotations;

namespace Stage1_Lesson.Models;

public record CreateReservationRequest
{
    [Required(ErrorMessage = "會議室名稱必填")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "會議室名稱長度需為 2～50 字")]
    public string RoomName { get; init; } = string.Empty;

    [Range(1, 4, ErrorMessage = "人數必須介於 1～4 人")]
    public int Guests { get; init; }

    [Required(ErrorMessage = "聯絡 Email 必填")]
    [EmailAddress(ErrorMessage = "Email 格式不正確")]
    public string ContactEmail { get; init; } = string.Empty;
}