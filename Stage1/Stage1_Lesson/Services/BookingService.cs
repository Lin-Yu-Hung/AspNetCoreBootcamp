namespace Stage1_Lesson.Services;

public class BookingService : IBookingService
{
    public BookingService(INotificationSender sender)
    {
        _sender = sender;
    }
    private readonly INotificationSender _sender;
    private readonly List<RoomPricingBase> _pricings = new List<RoomPricingBase>
    {
        new MeetingRoomPricing(),
        new TrainingRoomPricing(),
    };

    public async Task<string> BookAsync(string roomType, int hours, string email)
    {
        var bookingRoom = _pricings.FirstOrDefault(p => p.RoomType == roomType);
        if (bookingRoom == null) return $"沒有「{roomType}」這種場地";
        decimal fee = bookingRoom.Calculate(hours);
        return await _sender.SendAsync(email, $"{roomType} 預約 {hours} 小時，費用 {fee} 元");
    }
}