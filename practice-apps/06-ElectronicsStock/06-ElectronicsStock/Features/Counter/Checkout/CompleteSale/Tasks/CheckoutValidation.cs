namespace ElectronicsStock.Features.Counter.Checkout;

internal static class CheckoutValidation
{
    internal const long MaximumCash = 99_999_999_999_999;

    internal static Result<string> Validate(CheckoutRequest request, string operatorName)
    {
        #region Check the draft shape and fingerprint the exact attempted payment

        if (request.Attempt == Guid.Empty || request.Lines is not { Count: >= 1 and <= 100 }
            ||
            request.Lines.Any(
                line => line.Sku.IsNullOrEmpty() || line.Quantity is < 1 or > 1_000
                ||
                line.PriceMinor is < 0 or > StockRules.MaximumPrice
                || (line.Identifier is not null
                    && line.Quantity != 1)))
            return Result<string>.Failure("CART", "Review the products and quantities in the sale.");

        if (request.Lines.Select(line => (line.Sku, line.Identifier)).Distinct().Count() != request.Lines.Count)
            return Result<string>.Failure("CART", "Each device or bulk product can appear only once in the draft.");

        if (request.CashMinor is < 0 or > MaximumCash)
            return Result<string>.Failure("CASH", "Enter a valid cash amount.");

        var fingerprint = Convert.ToHexString(
            SHA256.HashData(
                JsonSerializer.SerializeToUtf8Bytes(
                new
                {
                    Operator = operatorName,
                    request.CashMinor,
                    request.Lines
                })));

        return Result<string>.Success(fingerprint);

        #endregion
    }
}
