using Stage1_Homework.Services.Interfaces;

namespace Stage1_Homework.Services;

public class EmailRentalNotifier : IRentalNotifier
{
    public string Channel => "Email";
    public async Task<string> NotifyAsync(string to, string message)
    {
        // Implementation for sending email notification
        await Task.Delay(100); // Simulate async operation
        return $"[{Channel}] sent to {to}: {message}";
    }
}