using System.ComponentModel.DataAnnotations;

namespace TechXpress.Web.Models;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "المحافظة مطلوبة")]
    public string Governorate { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم الموبايل مطلوب")]
    [RegularExpression(@"^01[0-9]{9}$", ErrorMessage = "أدخل رقم موبايل صحيح مكوّن من 11 رقم ويبدأ بـ 01")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "عنوان الشحن مطلوب")]
    public string ShippingAddress { get; set; } = string.Empty;

    public string? PromoCode { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public int ItemCount { get; set; }

    /// <summary>رصيد المحفظة المتاح للعميل.</summary>
    public decimal AvailableCredit { get; set; }

    /// <summary>هل يريد العميل استخدام رصيد المحفظة في هذا الطلب؟</summary>
    public bool UseStoreCredit { get; set; }
}
