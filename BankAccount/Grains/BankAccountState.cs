namespace BankAccount.Grains;

[GenerateSerializer]
public sealed class BankAccountState
{
    [Id(0)] public decimal Balance { get; set; }
    [Id(1)] public string OwnerName { get; set; } = "";
}
