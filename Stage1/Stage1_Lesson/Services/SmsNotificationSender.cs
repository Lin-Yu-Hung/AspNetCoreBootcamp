namespace Stage1_Lesson.Services;

public class SmsNotificationSender : INotificationSender
{
    public string Channel => "SMS";
    public async Task<string> SendAsync(string to, string message)
    {
        await Task.Delay(50); // 模擬送信的延遲
        return $"[{Channel}] 寄給 {to}：{message}";
    }
}