using ATMMachine.Business.Interfaces;
using ATMMachine.Domain.Delegates;
using ATMMachine.Domain.Entities;
using ATMMachine.Domain.Events;

namespace ATMMachine.Business.Services;

public class ATMService : IATMService
{
    private readonly BankAccount _account;

    public event WithdrawalCompletedEventHandler? WithdrawalCompleted;

    public ATMService(BankAccount account)
    {
        _account = account;
    }

    public void Withdraw(decimal amount)
    {
        bool isSuccessful;
        string message;

        if (amount <= 0)
        {
            isSuccessful = false;
            message = "Withdrawal amount must be greater than zero.";
        }
        else if (amount > _account.Balance)
        {
            isSuccessful = false;
            message = "Insufficient account balance.";
        }
        else
        {
            _account.Debit(amount);

            isSuccessful = true;
            message = $"Withdrawal of Rs. {amount:N2} successful.";
        }

        Console.WriteLine($"\nATM: {message}");

        // Raise the event
        WithdrawalCompleted?.Invoke(
            this,
            new WithdrawalEventArgs(
                amount,
                isSuccessful,
                message
            )
        );
    }
}
