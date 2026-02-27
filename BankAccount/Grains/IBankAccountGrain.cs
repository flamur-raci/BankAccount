namespace BankAccount.Grains;

public interface IBankAccountGrain : IGrainWithStringKey
{
    ValueTask SetOwner(string ownerName);
    ValueTask<OperationResult> Deposit(decimal amount);
    ValueTask<OperationResult> Withdraw(decimal amount);
    ValueTask<decimal> GetBalance();
    ValueTask<string> GetOwner();
}

[GenerateSerializer, Immutable]
public readonly record struct OperationResult(
    [property: Id(0)] bool Success,
    [property: Id(1)] decimal Balance,
    [property: Id(2)] string? Error = null)
{
    public static OperationResult Ok(decimal balance) => new(true, balance);
    public static OperationResult Fail(string error, decimal balance) => new(false, balance, error);
}
