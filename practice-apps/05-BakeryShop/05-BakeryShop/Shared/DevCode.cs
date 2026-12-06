namespace Shared;

public static class DevCode
{
    #region Validation and Result extensions

    public static bool IsNullOrEmpty([NotNullWhen(false)] this string? value) =>
        string.IsNullOrWhiteSpace(value);

    public static T RequireData<T>(this Result<T> result)
    {
        if (!result.IsSuccess || result.Data is not { } data)
            throw new InvalidOperationException("The successful action must return data.");

        return data;
    }

    public static Result<TOutput> ForwardFailure<TOutput, TInput>(this Result<TInput> result, string action)
    {
        if (!result.IsFailure)
            throw new InvalidOperationException("Only a failed result can be forwarded.");

        Trace.TraceWarning("{0}: {1} {2}", action, result.Error.Code, result.Error.Reason);

        return Result<TOutput>.Failure(result.Error.Code, result.Error.Reason);
    }

    internal static string Fingerprint<T>(this T request) =>
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(request)));

    internal static bool IsStorageError(this Exception exception) =>
        exception is Turso.Data.Sqlite.SqliteException or IOException or UnauthorizedAccessException;

    #endregion

    #region Bakery amounts and form feedback

    internal static string Money(this long minor) => (minor / 100m).ToString("N2", CultureInfo.CurrentCulture);

    internal static string SignedMoney(this long minor) =>
        (minor > 0 ? "+" : "") + minor.Money();

    internal static long? ReadMoney(this TextBox input) =>
        decimal.TryParse(input.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var value)
        && value is >= 0 and <= BakeryLimits.MaximumTender / 100m
        && value * 100 == decimal.Truncate(value * 100)
            ? (long)(value * 100)
            : null;

    internal static bool ShowFailure<T>(this Form form, Result<T> result)
    {
        if (!result.IsFailure)
            return false;

        MessageBox.Show(form, result.Error.Reason, form.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        return true;
    }

    internal static Label AddField(this FlowLayoutPanel panel, string caption, Control input)
    {
        var label = new Label
        {
            Text = caption,
            UseMnemonic = false,
            AutoSize = true,
            Margin = new Padding(3, 5, 0, 2)
        };

        input.Width = 282;
        input.AccessibleName = caption;
        input.Margin = new Padding(3, 2, 0, 8);

        panel.Controls.Add(label);
        panel.Controls.Add(input);

        return label;
    }

    #endregion
}
