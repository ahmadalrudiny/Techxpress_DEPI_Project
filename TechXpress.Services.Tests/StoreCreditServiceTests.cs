using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using TechXpress.Data.Context;
using TechXpress.Data.Entities;
using TechXpress.Data.UoW;
using TechXpress.Services.Implementations;

namespace TechXpress.Services.Tests;

public class StoreCreditServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _context;
    private readonly UnitOfWork _unitOfWork;
    private readonly StoreCreditService _service;

    public StoreCreditServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        _context.Users.Add(new ApplicationUser
        {
            Id = "wallet-user",
            UserName = "wallet@test.com",
            NormalizedUserName = "WALLET@TEST.COM",
            Email = "wallet@test.com",
            NormalizedEmail = "WALLET@TEST.COM",
            FullName = "Wallet Test",
            EmailConfirmed = true,
            SecurityStamp = Guid.NewGuid().ToString(),
            StoreCreditBalance = 10m
        });
        _context.SaveChanges();

        _unitOfWork = new UnitOfWork(_context);
        _service = new StoreCreditService(
            _unitOfWork, Mock.Of<ILogger<StoreCreditService>>());
    }

    [Fact]
    public async Task CreditTopUpAsync_AddsBalanceAndTransaction()
    {
        var result = await _service.CreditTopUpAsync("wallet-user", 500.5m, "cs_test_topup_1");

        Assert.True(result.Success);
        Assert.Equal(510.5m, await _service.GetBalanceAsync("wallet-user"));

        var transaction = await _context.StoreCreditTransactions.SingleAsync();
        Assert.Equal(StoreCreditTransactionType.WalletTopUp, transaction.Type);
        Assert.Equal(500.5m, transaction.Amount);
        Assert.Equal(510.5m, transaction.BalanceAfter);
        Assert.Equal("cs_test_topup_1", transaction.StripeSessionId);
    }

    [Fact]
    public async Task CreditTopUpAsync_SameStripeSession_IsIdempotent()
    {
        await _service.CreditTopUpAsync("wallet-user", 500m, "cs_test_topup_2");

        var second = await _service.CreditTopUpAsync("wallet-user", 500m, "cs_test_topup_2");

        Assert.True(second.Success);
        Assert.Equal(510m, await _service.GetBalanceAsync("wallet-user"));
        Assert.Single(await _context.StoreCreditTransactions
            .Where(t => t.StripeSessionId == "cs_test_topup_2")
            .ToListAsync());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(49.99)]
    [InlineData(50000.01)]
    public async Task CreditTopUpAsync_InvalidAmount_ReturnsFailure(decimal amount)
    {
        var result = await _service.CreditTopUpAsync("wallet-user", amount, "cs_test_invalid");

        Assert.False(result.Success);
        Assert.Equal(10m, await _service.GetBalanceAsync("wallet-user"));
    }

    [Fact]
    public async Task CreditTopUpAsync_MissingUser_ReturnsFailure()
    {
        var result = await _service.CreditTopUpAsync("missing-user", 500m, "cs_test_missing");

        Assert.False(result.Success);
    }

    public void Dispose()
    {
        _unitOfWork.Dispose();
        _context.Dispose();
        _connection.Dispose();
    }
}
