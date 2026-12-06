namespace WarehouseControl.Shared.Inventory;

internal static class WarehouseRules
{
    #region Code, quantity and business date rules

    internal const int MaximumQuantity = 1_000_000;

    internal static string Normalize(string value) => value.Trim().ToUpperInvariant();

    internal static bool IsCode(string value) => value.Length is >= 1 and <= 18
        && char.IsAsciiLetterOrDigit(value[0])
        && value.All(c => char.IsAsciiLetterOrDigit(c) || c == '-');

    internal static bool ReadQuantity(string value, out int quantity) =>
        int.TryParse(value.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out quantity)
        && quantity is >= 0 and <= MaximumQuantity;

    internal static DateOnly BusinessDate(DateTimeOffset now) =>
        DateOnly.FromDateTime(now.ToOffset(TimeSpan.FromMinutes(390)).DateTime);

    internal static string DayKey(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    internal static string Timestamp(DateTimeOffset now) => now.ToUniversalTime().ToString(
        "O",
        CultureInfo.InvariantCulture);

    #endregion
}
