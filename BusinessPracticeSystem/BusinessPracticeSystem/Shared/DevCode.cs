using BusinessPracticeSystem.Shared.Stock;
using System.Text;
using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Money;
using Microsoft.Data.Sqlite;
using System.Diagnostics.CodeAnalysis;

namespace Shared;

public static class DevCode
{
    #region String validation

    public static bool IsNullOrEmpty([NotNullWhen(false)] this string? value) => string.IsNullOrWhiteSpace(value);

    public static bool IsNullOrZeroLength([NotNullWhen(false)] this string? value) => string.IsNullOrEmpty(value);

    #endregion

    #region Checked practice money and quantity precision

    public static Result<ScaledValue> QuantityScaled(this decimal value, bool whole)
    {
        try
        {
            var scaled = checked(value * 1000m);

            if (value <= 0 || decimal.Truncate(scaled) != scaled || (whole && decimal.Truncate(value) != value))
                return Result<ScaledValue>.ValidationError(
                    "Enter a positive quantity with at most three decimal places; whole items cannot be fractional.");

            return Result<ScaledValue>.Success(new(checked((long)scaled)));
        }
        catch (OverflowException)
        {
            return Result<ScaledValue>.ValidationError("Quantity is too large.");
        }
    }

    public static Result<ScaledValue> MoneyMinor(this decimal value)
    {
        try
        {
            if (value < 0)
                return Result<ScaledValue>.ValidationError("Money cannot be negative.");

            return Result<ScaledValue>.Success(
                new(
                checked((long)decimal.Round(
                checked(value * 100m),
                0,
                MidpointRounding.AwayFromZero))));
        }
        catch (OverflowException)
        {
            return Result<ScaledValue>.ValidationError("Money value is too large.");
        }
    }

    public static Result<ScaledValue> PriceScaled(this decimal value)
    {
        try
        {
            var scaled = checked(value * 10000m);

            if (value < 0 || scaled != decimal.Truncate(scaled))
                return Result<ScaledValue>.ValidationError(
                    "Enter a nonnegative price with at most four decimal places.");

            return Result<ScaledValue>.Success(new(checked((long)scaled)));
        }
        catch (OverflowException)
        {
            return Result<ScaledValue>.ValidationError("Price is too large.");
        }
    }

    public static Result<ScaledValue> LineMinor(this long quantityScaled, long unitPriceScaled)
    {
        try
        {
            return checked(quantityScaled / 1000m * (unitPriceScaled / 10000m)).MoneyMinor();
        }
        catch (OverflowException)
        {
            return Result<ScaledValue>.ValidationError("Line total is too large.");
        }
    }

    #endregion

    #region Parameterized database commands

    public static SqliteCommand Command(
        this SqliteConnection connection,
        SqliteTransaction? transaction,
        string text,
        params (string Name, object? Value)[] values)
    {
        var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = text;
        command.CommandTimeout = 5;

        foreach (var value in values)
            command.Parameters.AddWithValue(value.Name, value.Value ?? DBNull.Value);

        return command;
    }

    public static int Apply(
        this SqliteConnection connection,
        SqliteTransaction? transaction,
        string text,
        params (string Name, object? Value)[] values)
    {
        using var command = connection.Command(transaction, text, values);

        return command.ExecuteNonQuery();
    }

    public static long Number(
        this SqliteConnection connection,
        SqliteTransaction? transaction,
        string text,
        params (string Name, object? Value)[] values)
    {
        using var command = connection.Command(transaction, text, values);
        var value = command.ExecuteScalar();

        return value is null or DBNull ? 0 : Convert.ToInt64(value);
    }

    #endregion

    #region Receipt presentation

    public static string ReceiptText(this SaleReceipt receipt, string heading = "RECEIPT")
    {
        var text = new StringBuilder();

        text.AppendLine(heading);

        text.AppendLine(receipt.SaleId);

        text.AppendLine(receipt.BusinessDate.ToString("yyyy-MM-dd") + "  " + receipt.Currency);

        text.AppendLine(new string('-', 38));

        foreach (var line in receipt.Lines)
        {
            text.AppendLine(line.Name);

            text.AppendLine($"  {line.Quantity:0.###} {line.Unit} x {line.UnitPrice:0.00##} = {line.Total:0.00}");

            if (line.Charges != 0)
                text.AppendLine($"  Included making/service charge: {line.Charges:0.00}");
        }

        text.AppendLine(new string('-', 38));

        text.AppendLine($"Subtotal  {receipt.Subtotal:0.00}");

        text.AppendLine($"Tax       {receipt.Tax:0.00}");

        text.AppendLine($"TOTAL     {receipt.Total:0.00}");

        text.AppendLine($"Tender    {receipt.Tender:0.00}");

        text.AppendLine($"Change    {receipt.Change:0.00}");

        return text.ToString();
    }

    #endregion
}
