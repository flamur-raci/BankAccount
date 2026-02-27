namespace BankAccount.Grains;

public sealed class BankAccountGrain(
    [PersistentState("account", "bankAccountStore")] IPersistentState<BankAccountState> state)
    : Grain, IBankAccountGrain
{
    public async ValueTask SetOwner(string ownerName)
    {
        state.State.OwnerName = ownerName;
        await state.WriteStateAsync();
    }

    public async ValueTask<OperationResult> Deposit(decimal amount)
    {
        if (amount <= 0)
            return OperationResult.Fail("Amount must be positive", state.State.Balance);

        state.State.Balance += amount;
        await state.WriteStateAsync();
        return OperationResult.Ok(state.State.Balance);
    }

    public async ValueTask<OperationResult> Withdraw(decimal amount)
    {
        if (amount <= 0)
            return OperationResult.Fail("Amount must be positive", state.State.Balance);

        if (amount > state.State.Balance)
            return OperationResult.Fail("Insufficient funds", state.State.Balance);

        state.State.Balance -= amount;
        await state.WriteStateAsync();
        return OperationResult.Ok(state.State.Balance);
    }

    public ValueTask<decimal> GetBalance() => ValueTask.FromResult(state.State.Balance);

    public ValueTask<string> GetOwner() => ValueTask.FromResult(state.State.OwnerName);
}
