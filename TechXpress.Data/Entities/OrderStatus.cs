using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechXpress.Data.Entities;

public enum OrderStatus
{
    Pending,
    Paid,
    Shipped,
    Delivered,
    Cancelled,

    /// <summary>تم إرجاع الطلب بعد التوصيل واسترداد قيمته إلى المحفظة.</summary>
    Returned
}
