
using ATMMachine.Domain.Events;

namespace ATMMachine.Notifications.Interfaces;

public interface INotificationService
{
    void SendNotification(
        object? sender,
        WithdrawalEventArgs e);
}
