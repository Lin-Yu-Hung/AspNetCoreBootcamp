using Stage1_Lesson.Exceptions;
using Stage1_Lesson.Models;

namespace Stage1_Lesson.Services;

// 暫時用記憶體當資料庫 → 必須是 Singleton，所有請求才會看到同一份資料
// 1.4 學過 Singleton 共用狀態有 Race Condition，所以讀寫都包在 lock 裡
public class ReservationService : IReservationService
{
    private readonly List<ReservationDto> _reservations = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public List<ReservationDto> GetAll()
    {
        lock (_lock)
        {
            return _reservations.ToList();   // 回傳複本，避免外面拿到內部 List 直接修改
        }
    }

    public ReservationDto? GetById(int id)
    {
        lock (_lock)
        {
            return _reservations.FirstOrDefault(r => r.Id == id);   // 找不到回 null
        }
    }

    public ReservationDto Create(CreateReservationRequest request)
    {
        lock (_lock)
        {
            bool isDuplicated = _reservations.Any(r =>
                r.RoomName == request.RoomName && r.ContactEmail == request.ContactEmail);

            if (isDuplicated)
            {
                // 業務規則衝突：直接丟例外，交給全局 Middleware 轉成 409
                throw new BusinessException(
                    $"{request.ContactEmail} 已預約過 {request.RoomName}",
                    StatusCodes.Status409Conflict);
            }

            var reservation = new ReservationDto(
                Id: _nextId++,
                RoomName: request.RoomName,
                Guests: request.Guests,
                ContactEmail: request.ContactEmail,
                CreatedAt: DateTime.Now);

            _reservations.Add(reservation);
            return reservation;
        }
    }

    public bool Cancel(int id)
    {
        lock (_lock)
        {
            var reservation = _reservations.FirstOrDefault(r => r.Id == id);
            if (reservation is null) return false;

            _reservations.Remove(reservation);
            return true;
        }
    }
}