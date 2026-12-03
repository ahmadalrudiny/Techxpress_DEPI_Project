using Microsoft.Extensions.Logging;
using TechXpress.Data.Entities;
using TechXpress.Data.UoW;
using TechXpress.Services.Interfaces;
using TechXpress.Services.Models;

namespace TechXpress.Services.Implementations;

public class StoreCreditService : IStoreCreditService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<StoreCreditService> _logger;

    public StoreCreditService(IUnitOfWork unitOfWork, ILogger<StoreCreditService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public Task<decimal> GetBalanceAsync(string userId)
        => _unitOfWork.StoreCredits.GetBalanceAsync(userId);

    public async Task<StoreCreditSummaryDto?> GetSummaryAsync(string userId)
    {
        var user = await _unitOfWork.StoreCredits.GetUserAsync(userId);
        if (user == null) return null;

        var transactions = await _unitOfWork.StoreCredits.GetTransactionsAsync(userId);

        return new StoreCreditSummaryDto(
            user.StoreCreditBalance,
            transactions.Select(t => new StoreCreditTransactionDto(
                t.Id,
                t.Amount,
                t.BalanceAfter,
                t.Type,
                t.OrderId,
                t.Description,
                t.CreatedAt)).ToList());
    }

    public async Task<(bool Success, string Message)> CreditAsync(
        string userId, decimal amount, string description, int? orderId = null)
    {
        if (amount <= 0)
            return (false, "قيمة الرصيد يجب أن تكون أكبر من الصفر.");

        var user = await _unitOfWork.StoreCredits.GetUserAsync(userId);
        if (user == null)
            return (false, "المستخدم غير موجود.");

        user.StoreCreditBalance += amount;

        await _unitOfWork.StoreCredits.AddTransactionAsync(new StoreCreditTransaction
        {
            UserId = userId,
            Amount = amount,
            BalanceAfter = user.StoreCreditBalance,
            Type = StoreCreditTransactionType.AdminAdjustment,
            OrderId = orderId,
            Description = Clamp(description, 300)
        });

        await _unitOfWork.SaveChangesAsync();
        _logger.LogInformation("Store credit {Amount} added to user {UserId}", amount, userId);

        return (true, $"تمت إضافة ج.م {amount:F2} إلى رصيد المحفظة.");
    }

    public async Task<(bool Success, string Message)> CreditTopUpAsync(
        string userId, decimal amount, string stripeSessionId)
    {
        if (amount < 50m || amount > 50000m)
            return (false, "مبلغ الشحن يجب أن يكون بين 50.00 ج.م و50,000.00 ج.م.");

        if (string.IsNullOrWhiteSpace(stripeSessionId))
            return (false, "بيانات جلسة الدفع غير صالحة.");

        var existing = await _unitOfWork.StoreCredits
            .GetByStripeSessionIdAsync(stripeSessionId);
        if (existing != null)
            return (true, "تم شحن المحفظة مسبقًا.");

        var user = await _unitOfWork.StoreCredits.GetUserAsync(userId);
        if (user == null)
            return (false, "المستخدم غير موجود.");

        var roundedAmount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        user.StoreCreditBalance += roundedAmount;

        await _unitOfWork.StoreCredits.AddTransactionAsync(new StoreCreditTransaction
        {
            UserId = userId,
            Amount = roundedAmount,
            BalanceAfter = user.StoreCreditBalance,
            Type = StoreCreditTransactionType.WalletTopUp,
            StripeSessionId = stripeSessionId.Trim(),
            Description = Clamp($"شحن المحفظة عبر Stripe — ج.م {roundedAmount:F2}", 300)
        });

        await _unitOfWork.SaveChangesAsync();
        _logger.LogInformation("Wallet topped up: {Amount} for user {UserId} via {SessionId}",
            roundedAmount, userId, stripeSessionId);

        return (true, $"تم شحن محفظتك بمبلغ ج.م {roundedAmount:F2} بنجاح.");
    }

    private static string Clamp(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value)) return "تعديل رصيد";
        return value.Length <= maxLength ? value : value[..maxLength];
    }
}
