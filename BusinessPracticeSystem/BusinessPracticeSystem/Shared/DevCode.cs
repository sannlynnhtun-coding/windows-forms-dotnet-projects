using System.Diagnostics.CodeAnalysis;

namespace Shared;

public static class DevCode
{
    #region String validation

    public static bool IsNullOrEmpty([NotNullWhen(false)] this string? value) => string.IsNullOrWhiteSpace(value);

    public static bool IsNullOrZeroLength([NotNullWhen(false)] this string? value) => string.IsNullOrEmpty(value);

    #endregion
}
