namespace Stage1_Lesson.Services;

// 合約：凡是「會送通知的東西」都要有這兩個成員
public interface INotificationSender
{
    string Channel { get; } // 送通知的管道
    Task<string> SendAsync(string to, string message); // 送通知的動作
}