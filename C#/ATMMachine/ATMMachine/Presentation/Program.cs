using ATMMachine.Business.Interfaces;
using ATMMachine.Business.Services;
using ATMMachine.Domain.Entities;
using ATMMachine.Notifications.Interfaces;
using ATMMachine.Notifications.Services;

namespace ATMMachine.Presentation;

internal class Program
{
    static void Main(string[] args)
    {
        // Create Bank Account
        BankAccount account = new("Yojana", 10000);

        // Create ATM Service
        IATMService atmService = new ATMService(account);

        // Create Notification Services
        List<INotificationService> notificationServices =
        [
            new SMSService(),
            new WhatsAppService()
        ];

        // Create ATM Menu
        ATMMenu menu = new(
            atmService,
            account,
            notificationServices
        );

        // Start Application
        menu.Start();

        Console.ReadLine();
    }
}
