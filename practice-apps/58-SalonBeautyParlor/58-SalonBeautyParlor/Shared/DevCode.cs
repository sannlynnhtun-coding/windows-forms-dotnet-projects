using System.Diagnostics.CodeAnalysis;

namespace Shared;

public static class DevCode
{
    #region String extensions

    public static bool IsNullOrEmpty([NotNullWhen(false)] this string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    #endregion
}
