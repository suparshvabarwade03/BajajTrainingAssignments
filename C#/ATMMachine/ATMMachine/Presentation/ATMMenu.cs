
using ATMMachine.Business.Interfaces;
using ATMMachine.Domain.Entities;
using ATMMachine.Notifications.Interfaces;

namespace ATMMachine.Presentation;

public class ATMMenu
{
    private readonly IATMService _atmService;
    private readonly BankAccount _account;
    private readonly IEnumerable<INotificationService> _notificationServices;

    public ATMMenu(
        IATMService atmService,
        BankAccount account,
        IEnumerable<INotificationService> notificationServices)
    {
        _atmService = atmService;
        _account = account;
        _notificationServices = notificationServices;
    }

    public void Start()
    {
        Console.WriteLine("========== ATM MACHINE ==========");

        Console.WriteLine($"\nAccount Holder: {_account.AccountHolder}");
        Console.WriteLine($"Available Balance: Rs. {_account.Balance:N2}");

        // Ask for notification subscriptions
        var subscribedServices = new List<INotificationService>();

        foreach (var service in _notificationServices)
        {
            Console.Write($"\nSubscribe to {service.GetType().Name}? (yes/no): ");

            string? choice = Console.ReadLine();

            if (string.Equals(
                choice?.Trim(),
                "yes",
                StringComparison.OrdinalIgnoreCase))
            {
                // Subscribe to the event
                _atmService.WithdrawalCompleted += service.SendNotification;

                subscribedServices.Add(service);
            }
        }

        // Accept withdrawal amount
        Console.Write("\nEnter withdrawal amount: ");

        if (decimal.TryParse(Console.ReadLine(), out decimal amount))
        {
            _atmService.Withdraw(amount);

            // No subscribers
            if (subscribedServices.Count == 0)
            {
                Console.WriteLine(
                    "\nYou have not subscribed to any notification service."
                );
            }
        }
        else
        {
            Console.WriteLine("\nInvalid amount. Please enter a valid number.");
        }

        // Unsubscribe after the transaction
        foreach (var service in subscribedServices)
        {
            _atmService.WithdrawalCompleted -= service.SendNotification;
        }

        Console.WriteLine($"\nRemaining Balance: Rs. {_account.Balance:N2}");

        Console.WriteLine("\n========== TRANSACTION COMPLETED ==========");
    }
}
