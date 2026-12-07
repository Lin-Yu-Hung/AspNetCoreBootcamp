using Microsoft.Extensions.Options;
using Stage1_Lesson.Options;

namespace Stage1_Lesson.Services;

public class BookingService : IBookingService
{
    public BookingService(INotificationSender sender, IOptions<BookingOptions> options)
    {
        _sender = sender;
        _options = options.Value;          // 取出真正的設定物件存起來
    }
    private readonly INotificationSender _sender;
    private readonly BookingOptions _options;
    private readonly List<RoomPricingBase> _pricings = new List<RoomPricingBase>
    {
        new MeetingRoomPricing(),
        new TrainingRoomPricing(),
    };

    public async Task<string> BookAsync(string roomType, int hours, string email)
    {
        // 邊界：0、負數擋掉；剛好等於上限可以；超過上限擋掉
        if (hours <= 0 || hours > _options.MaxHoursPerBooking)
            return $"時數需介於 1～{_options.MaxHoursPerBooking} 小時";

        var bookingRoom = _pricings.FirstOrDefault(p => p.RoomType == roomType);
        if (bookingRoom == null) return $"沒有「{roomType}」這種場地";
        decimal fee = bookingRoom.Calculate(hours);
        return await _sender.SendAsync(email, $"{roomType} 預約 {hours} 小時，費用 {fee} 元");
    }
}