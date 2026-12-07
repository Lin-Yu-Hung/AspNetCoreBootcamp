using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stage1_Lesson.Models;
using Stage1_Lesson.Options;

namespace Stage1_Lesson.Controllers;

[ApiController]
[Route("[controller]")]
public class ConfigDemoController : ControllerBase
{
    private readonly IConfiguration _configuration;       // 框架內建，免註冊就能注入
    private readonly IWebHostEnvironment _environment;    // 框架內建，可查目前環境
    private readonly BookingOptions _bookingOptions;

    public ConfigDemoController(
        IConfiguration configuration,
        IWebHostEnvironment environment,
        IOptions<BookingOptions> bookingOptions)
    {
        _configuration = configuration;
        _environment = environment;
        _bookingOptions = bookingOptions.Value;
    }

    // 示範：用字串 key 直接讀（教學用，正式專案少用）
    [HttpGet("raw")]
    public ConfigRawDto Raw()
    {
        string? message = _configuration["Booking:WelcomeMessage"];
        int maxHours = _configuration.GetValue<int>("Booking:MaxHoursPerBooking");
        string? typo = _configuration["Booking:MaxHour"];   // 故意打錯 key
        return new ConfigRawDto(_environment.EnvironmentName, message, maxHours, typo);
    }

    // 示範：Options Pattern 綁好的整個物件
    [HttpGet("options")]
    public BookingOptions GetOptions()
    {
        return _bookingOptions;
    }

    // 示範：DateTime 計算 + 格式化
    [HttpGet("cancel-deadline")]
    public string CancelDeadline()
    {
        DateTime now = DateTime.Now;
        DateTime deadline = now.AddHours(_bookingOptions.CancelDeadlineHours);
        return $"現在 {now:yyyy-MM-dd HH:mm}，可免費取消到 {deadline:yyyy-MM-dd HH:mm}";
    }
}