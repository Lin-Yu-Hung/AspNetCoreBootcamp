using Microsoft.AspNetCore.Mvc;
using Stage1_Lesson.Services;

namespace Stage1_Lesson.Controllers;

[ApiController]
[Route("[controller]")]
public class OopDemoController : ControllerBase
{
    private readonly IBookingService _bookingService;
    public OopDemoController(IBookingService bookingService) // Controller 也只依賴介面
    {
        _bookingService = bookingService;
    }
    [HttpGet("pricing")]
    public List<string> Pricing(int hours = 2)
    {
        var pricings = new List<RoomPricingBase>
        {
            new MeetingRoomPricing(),
            new TrainingRoomPricing(),
        };
        return pricings
            .Select(p => $"{p.RoomType} {hours} 小時：{p.Calculate(hours)} 元")
            .ToList();
    }
    [HttpGet("book")]
    public async Task<string> Book(string roomType, int hours, string email)
    {
        return await _bookingService.BookAsync(roomType, hours, email);
    }
}