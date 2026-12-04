using ATMMachine.Domain.Delegates;

namespace ATMMachine.Business.Interfaces;

public interface IATMService
{
    event WithdrawalCompletedEventHandler? WithdrawalCompleted;

    void Withdraw(decimal amount);
}
