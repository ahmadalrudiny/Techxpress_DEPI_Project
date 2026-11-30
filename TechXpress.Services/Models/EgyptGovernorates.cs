namespace TechXpress.Services.Models;

/// <summary>
/// القائمة الرسمية لمحافظات مصر المستخدمة في التسجيل وعنوان الشحن
/// وفي تجميع مبيعات لوحة الإدارة حسب المحافظة.
/// </summary>
public static class EgyptGovernorates
{
    public static IReadOnlyList<string> All { get; } = new[]
    {
        "القاهرة",
        "الجيزة",
        "الإسكندرية",
        "الدقهلية",
        "البحر الأحمر",
        "البحيرة",
        "الفيوم",
        "الغربية",
        "الإسماعيلية",
        "المنوفية",
        "المنيا",
        "القليوبية",
        "الوادي الجديد",
        "الشرقية",
        "السويس",
        "أسوان",
        "أسيوط",
        "بني سويف",
        "بورسعيد",
        "دمياط",
        "جنوب سيناء",
        "كفر الشيخ",
        "مطروح",
        "الأقصر",
        "قنا",
        "شمال سيناء",
        "سوهاج"
    };

    public static bool IsValid(string? governorate)
        => !string.IsNullOrWhiteSpace(governorate)
           && All.Contains(governorate.Trim(), StringComparer.Ordinal);
}
