namespace Shared;

public static class DevCode
{
    #region String validation

    public static bool IsNullOrEmpty(this string value) => string.IsNullOrWhiteSpace(value);

    public static bool IsNullOrZeroLength(this string value) => string.IsNullOrEmpty(value);

    #endregion
}
