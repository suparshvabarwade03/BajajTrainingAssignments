
using ATMMachine.Domain.Events;
using ATMMachine.Notifications.Interfaces;

namespace ATMMachine.Notifications.Services;

public class WhatsAppService : INotificationService
{
    public void SendNotification(
        object? sender,
        WithdrawalEventArgs e)
    {
        Console.WriteLine("\n--- WhatsApp Notification ---");

        Console.WriteLine(
            $"Message: {e.Message}"
        );
    }
}
