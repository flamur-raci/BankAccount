using BankAccount.Grains;
using Orleans.TestingHost;
using Xunit;

namespace BankAccount.Tests;

[Collection(ClusterCollection.Name)]
public class BankAccountGrainTests(ClusterFixture fixture)
{
    private IBankAccountGrain GetGrain() =>
        fixture.Cluster.GrainFactory.GetGrain<IBankAccountGrain>($"test-{Guid.NewGuid()}");

    [Fact]
    public async Task Deposit_2000_ReturnsCorrectBalance()
    {
        var grain = GetGrain();

        var result = await grain.Deposit(2000m);

        Assert.True(result.Success);
        Assert.Equal(2000m, result.Balance);
        Assert.Equal(2000m, await grain.GetBalance());
    }

    [Fact]
    public async Task Withdraw_500_WhenBalanceIs2000_Succeeds()
    {
        var grain = GetGrain();
        await grain.Deposit(2000m);

        var result = await grain.Withdraw(500m);

        Assert.True(result.Success);
        Assert.Equal(1500m, result.Balance);
    }

    [Fact]
    public async Task Withdraw_3000_WhenBalanceIs2000_Fails()
    {
        var grain = GetGrain();
        await grain.Deposit(2000m);

        var result = await grain.Withdraw(3000m);

        Assert.False(result.Success);
        Assert.Equal("Insufficient funds", result.Error);
        Assert.Equal(2000m, result.Balance);
    }

    [Fact]
    public async Task Deposit_NegativeAmount_Fails()
    {
        var grain = GetGrain();

        var result = await grain.Deposit(-100m);

        Assert.False(result.Success);
        Assert.Equal("Amount must be positive", result.Error);
    }

    [Fact]
    public async Task Withdraw_ZeroAmount_Fails()
    {
        var grain = GetGrain();
        await grain.Deposit(1000m);

        var result = await grain.Withdraw(0m);

        Assert.False(result.Success);
    }
}

public sealed class ClusterFixture : IAsyncLifetime
{
    public TestCluster Cluster { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        var builder = new TestClusterBuilder();
        builder.AddSiloBuilderConfigurator<TestSiloConfigurator>();
        Cluster = builder.Build();
        await Cluster.DeployAsync();
    }

    public async Task DisposeAsync() => await Cluster.StopAllSilosAsync();

    private sealed class TestSiloConfigurator : ISiloConfigurator
    {
        public void Configure(ISiloBuilder siloBuilder) =>
            siloBuilder.AddMemoryGrainStorage("bankAccountStore");
    }
}

[CollectionDefinition(ClusterCollection.Name)]
public sealed class ClusterCollection : ICollectionFixture<ClusterFixture>
{
    public const string Name = "Cluster";
}
