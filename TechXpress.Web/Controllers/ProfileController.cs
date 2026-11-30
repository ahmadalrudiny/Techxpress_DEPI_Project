using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TechXpress.Data.Entities;
using TechXpress.Services.Interfaces;
using TechXpress.Services.Models;
using TechXpress.Web.Models;

namespace TechXpress.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IOrderService _orderService;
    private readonly IStoreCreditService _storeCreditService;
    private readonly IPaymentService _paymentService;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IOrderService orderService,
        IStoreCreditService storeCreditService,
        IPaymentService paymentService,
        ILogger<ProfileController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _orderService = orderService;
        _storeCreditService = storeCreditService;
        _paymentService = paymentService;
        _logger = logger;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var model = new ProfileViewModel
        {
            FullName = user.FullName,
            Address = user.Address ?? string.Empty,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            Email = user.Email ?? string.Empty,
            Governorate = user.Governorate ?? string.Empty,
            City = user.City ?? string.Empty,
            PostalCode = user.PostalCode ?? string.Empty,
            StoreCreditBalance = user.StoreCreditBalance
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var model = new EditProfileViewModel
        {
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Address = user.Address ?? string.Empty,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            Governorate = user.Governorate ?? string.Empty,
            City = user.City ?? string.Empty,
            PostalCode = user.PostalCode ?? string.Empty
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditProfileViewModel model)
    {
        if (!string.IsNullOrWhiteSpace(model.Governorate)
            && !EgyptGovernorates.IsValid(model.Governorate))
        {
            ModelState.AddModelError(nameof(model.Governorate),
                "اختر محافظة صحيحة من القائمة.");
        }

        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        user.FullName = model.FullName;
        user.Address = model.Address;
        user.PhoneNumber = model.PhoneNumber;
        user.Governorate = string.IsNullOrWhiteSpace(model.Governorate)
            ? null
            : model.Governorate.Trim();
        user.City = model.City;
        user.PostalCode = model.PostalCode;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        _logger.LogInformation("User {UserId} updated profile", user.Id);
        TempData["SuccessMessage"] = "تم تحديث الملف الشخصي بنجاح.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult ChangePassword() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        await _signInManager.RefreshSignInAsync(user);
        _logger.LogInformation("User {UserId} changed password", user.Id);
        TempData["SuccessMessage"] = "تم تغيير كلمة المرور بنجاح.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Orders()
    {
        var userId = CurrentUserId;
        if (userId == null) return Challenge();

        var orders = await _orderService.GetUserOrdersAsync(userId);
        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> OrderDetails(int id)
    {
        var userId = CurrentUserId;
        if (userId == null) return Challenge();

        // الخدمة تتحقق من أن الطلب يخص هذا المستخدم
        var order = await _orderService.GetOrderAsync(id, userId);
        if (order == null) return NotFound();

        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var userId = CurrentUserId;
        if (userId == null) return Challenge();

        var (success, message) = await _orderService.CancelOrderAsync(id, userId);
        TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;
        return RedirectToAction(nameof(Orders));
    }

    /// <summary>إرجاع طلب تم توصيله واسترداد قيمته إلى محفظة العميل.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReturnOrder(int id)
    {
        var userId = CurrentUserId;
        if (userId == null) return Challenge();

        var (success, message) = await _orderService.ReturnOrderAsync(id, userId);
        TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;
        return RedirectToAction(nameof(OrderDetails), new { id });
    }

    /// <summary>صفحة المحفظة: الرصيد، الشحن، وحركات الرصيد.</summary>
    [HttpGet]
    public async Task<IActionResult> Credit(string? session_id, string? topup)
    {
        var userId = CurrentUserId;
        if (userId == null) return Challenge();

        if (string.Equals(topup, "cancelled", StringComparison.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = "تم إلغاء عملية شحن المحفظة، ولم يُخصم أي مبلغ.";
            return RedirectToAction(nameof(Credit));
        }

        if (!string.IsNullOrWhiteSpace(session_id)
            && string.Equals(topup, "success", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                var (success, message, _) =
                    await _paymentService.ConfirmWalletTopUpAsync(session_id, userId);
                TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to confirm wallet top-up {SessionId} for user {UserId}",
                    session_id, userId);
                TempData["ErrorMessage"] =
                    "تعذّر تأكيد شحن المحفظة. إذا تم خصم المبلغ، يُرجى التواصل مع الدعم.";
            }

            return RedirectToAction(nameof(Credit));
        }

        var summary = await _storeCreditService.GetSummaryAsync(userId);
        if (summary == null) return Challenge();

        return View(summary);
    }

    /// <summary>بدء جلسة Stripe لشحن المحفظة بمبلغ يختاره العميل.</summary>
    [HttpPost]
    [Authorize(Roles = "Customer")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TopUp(decimal amount)
    {
        var userId = CurrentUserId;
        if (userId == null) return Challenge();

        try
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var (success, message, sessionUrl) =
                await _paymentService.CreateWalletTopUpSessionAsync(userId, amount, baseUrl);

            if (!success || string.IsNullOrWhiteSpace(sessionUrl))
            {
                TempData["ErrorMessage"] = message;
                return RedirectToAction(nameof(Credit));
            }

            return Redirect(sessionUrl);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start wallet top-up for user {UserId}", userId);
            TempData["ErrorMessage"] =
                "تعذّر بدء عملية شحن المحفظة. يُرجى المحاولة مرة أخرى.";
            return RedirectToAction(nameof(Credit));
        }
    }
}
