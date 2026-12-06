namespace Stage1_Lesson.Services;

public class EmailNotificationSender : INotificationSender
{
    public string Channel => "Email";
    public async Task<string> SendAsync(string to, string message)
    {
        await Task.Delay(500); // 模擬送信的延遲
        return $"[{Channel}] 寄給 {to}：{message}";
    }
}