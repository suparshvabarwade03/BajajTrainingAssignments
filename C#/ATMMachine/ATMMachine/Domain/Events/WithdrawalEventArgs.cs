namespace ATMMachine.Domain.Events;

public class WithdrawalEventArgs : EventArgs
{
    public decimal Amount { get; }
    public bool IsSuccessful { get; }
    public string Message { get; }

    public WithdrawalEventArgs(
        decimal amount,
        bool isSuccessful,
        string message)
    {
        Amount = amount;
        IsSuccessful = isSuccessful;
        Message = message;
    }
}
