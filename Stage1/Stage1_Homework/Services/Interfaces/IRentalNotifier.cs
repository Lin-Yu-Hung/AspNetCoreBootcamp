namespace Stage1_Homework.Services.Interfaces;

public interface IRentalNotifier
{
    string Channel { get; } // 送通知的管道
    Task<string> NotifyAsync(string to, string message);
}