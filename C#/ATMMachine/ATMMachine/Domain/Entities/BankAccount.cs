namespace ATMMachine.Domain.Entities;

public class BankAccount
{
    public string AccountHolder { get; private set; }

    public decimal Balance { get; private set; }

    public BankAccount(string accountHolder, decimal balance)
    {
        AccountHolder = accountHolder;
        Balance = balance;
    }

    public void Debit(decimal amount)
    {
        Balance -= amount;
    }
}
