namespace ElectronicsStock.Features.Inventory.Intake;

internal static class IntakeValidation
{
    internal static Result<string[]> Validate(StockProduct product, ReceiveStockRequest request)
    {
        #region Validate the shape of the incoming stock

        if (product.Tracking == "None")
        {
            return request.Quantity is >= 1 and <= 1_000_000
                ? Result<string[]>.Success([])
                : Result<string[]>.Failure("QUANTITY", "Enter a whole quantity from 1 to 1,000,000.");
        }

        var lines = request.Identifiers.Split(
            ['\r', '\n'],
            StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        if (lines.Length is < 1 or > 1000)
            return Result<string[]>.Failure("IDENTIFIERS", "Enter between 1 and 1,000 identifiers, one per line.");

        var values = new HashSet<string>(StringComparer.Ordinal);

        foreach (var line in lines)
        {
            var value = DeviceIdentifier.Normalize(product.Tracking, line);

            if (value is null)
                return Result<string[]>.Failure(
                    "IDENTIFIER_FORMAT",
                    $"Enter valid {product.Tracking} identifiers, one per line.");

            if (!values.Add(value))
                return Result<string[]>.Failure("DUPLICATE", $"Duplicate identifier {value}. No stock was received.");
        }

        return Result<string[]>.Success(values.ToArray());

        #endregion
    }
}
