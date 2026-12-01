using BusinessPracticeSystem.Shared.Stock;
using System.Text;
using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Money;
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

    public static System.Data.IDataReader ReadRows(
        this TursoConnection connection,
        DbTransaction? transaction,
        string text,
        params (string Name, object? Value)[] values) =>
        connection.ExecuteReader(DatabaseCommand(transaction, text, values));

    public static int Apply(
        this TursoConnection connection,
        DbTransaction? transaction,
        string text,
        params (string Name, object? Value)[] values) =>
        connection.Execute(DatabaseCommand(transaction, text, values));

    public static long Number(
        this TursoConnection connection,
        DbTransaction? transaction,
        string text,
        params (string Name, object? Value)[] values) =>
        connection.ExecuteScalar<long>(DatabaseCommand(transaction, text, values));

    public static string? Text(
        this TursoConnection connection,
        DbTransaction? transaction,
        string text,
        params (string Name, object? Value)[] values) =>
        connection.ExecuteScalar<string>(DatabaseCommand(transaction, text, values));

    public static bool IsConstraintViolation(this TursoException exception) =>
        exception.Message.Contains("constraint failed", StringComparison.OrdinalIgnoreCase);

    private static CommandDefinition DatabaseCommand(
        DbTransaction? transaction,
        string text,
        (string Name, object? Value)[] values) =>
        new(text, new PracticeParameters(values), transaction, commandTimeout: 5);

    private sealed class PracticeParameters((string Name, object? Value)[] values) : SqlMapper.IDynamicParameters
    {
        public void AddParameters(System.Data.IDbCommand command, SqlMapper.Identity identity)
        {
            foreach (var value in values)
            {
                var parameter = command.CreateParameter();
                parameter.ParameterName = value.Name;
                parameter.Value = value.Value ?? DBNull.Value;

                command.Parameters.Add(parameter);
            }
        }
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
