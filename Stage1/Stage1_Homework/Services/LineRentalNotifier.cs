using Stage1_Homework.Services.Interfaces;

namespace Stage1_Homework.Services;

public class LineRentalNotifier : IRentalNotifier
{
    public string Channel => "Line";
    public async Task<string> NotifyAsync(string to, string message)
    {
        // Implementation for sending Line notification
        await Task.Delay(50); // Simulate async operation
        return $"[{Channel}] sent to {to}: {message}";
    }
}