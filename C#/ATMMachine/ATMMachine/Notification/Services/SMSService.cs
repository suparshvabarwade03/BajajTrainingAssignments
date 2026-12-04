
using ATMMachine.Domain.Events;
using ATMMachine.Notifications.Interfaces;

namespace ATMMachine.Notifications.Services;

public class SMSService : INotificationService
{
    public void SendNotification(
        object? sender,
        WithdrawalEventArgs e)
    {
        Console.WriteLine("\n--- SMS Notification ---");

        Console.WriteLine(
            $"Message: {e.Message}"
        );
    }
}
