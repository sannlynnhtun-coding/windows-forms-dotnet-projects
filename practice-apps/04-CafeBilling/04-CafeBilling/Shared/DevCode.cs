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

    #region Workflow result helpers

    public static T RequireData<T>(this Result<T> result)
    {
        var data = result.Data;

        if (!result.IsSuccess || data is null)
            throw new InvalidOperationException("The successful workflow step must return data.");

        return data;
    }

    public static Result<TOutput> ForwardFailure<TOutput, TInput>(
        this Result<TInput> result,
        string action,
        string step)
    {
        if (!result.IsFailure)
            throw new InvalidOperationException("Only a failed result can be forwarded.");

        Trace.TraceWarning("{0} {1} {2}: {3}", action, step, result.Error.Code, result.Error.Reason);

        return Result<TOutput>.Failure(result.Error.Code, result.Error.Reason);
    }

    #endregion

    #region Café amount and feedback extensions

    internal static string CafeMoney(this long minor) =>
        (minor / 100m).ToString("N2", CultureInfo.CurrentCulture);

    internal static long? ReadCafeAmount(this TextBox input)
    {
        return decimal.TryParse(input.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var amount)
            && amount is >= 0 and <= 10_000_000_000m
            && amount * 100 == decimal.Truncate(amount * 100)
            ? (long)(amount * 100)
            : null;
    }

    internal static bool ShowCafeFailure<T>(this Form form, Result<T> result)
    {
        if (!result.IsFailure)
            return false;

        MessageBox.Show(form, result.Error.Reason, form.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        return true;
    }

    #endregion
}
