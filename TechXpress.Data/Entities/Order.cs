using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechXpress.Data.Entities;

public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }   

    /// <summary>قيمة رصيد المحفظة المستخدمة في هذا الطلب (تُخصم من الإجمالي).</summary>
    public decimal StoreCreditUsed { get; set; }

    public string? PromoCode { get; set; }          
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public string? PaymentIntentId { get; set; }

    /// <summary>معرّف جلسة Stripe Checkout الأخيرة — يُستخدم لاستئناف الدفع أو تأكيده عند إعادة المحاولة.</summary>
    public string? StripeSessionId { get; set; }

    /// <summary>المحافظة التي اختارها العميل عند إتمام الطلب (قيمة من قائمة المحافظات).</summary>
    public string? ShippingGovernorate { get; set; }

    public string? ShippingAddress { get; set; }

    /// <summary>رقم الموبايل الذي أدخله العميل عند إتمام الطلب.</summary>
    public string? ShippingPhone { get; set; }

    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}