namespace ElectronicsStock.Features.Counter.Checkout;

internal static class CheckoutEligibility
{
    internal static Result<CheckoutPlan> Prepare(
        SqliteConnection connection,
        SqliteTransaction transaction,
        CheckoutRequest request,
        DateTimeOffset now)
    {
        #region Recheck stock, identifiers, prices and tender against the current catalog

        var day = StoreDay.From(now);
        var lines = new List<ReceiptLine>(request.Lines.Count);

        foreach (var pick in request.Lines)
        {
            var product = StockCatalog.Find(connection, transaction, pick.Sku);

            if (product is null || product.Active == 0 || product.PriceMinor != pick.PriceMinor
                ||
                product.Available < pick.Quantity)
                return CartChanged();

            var identifier = pick.Identifier;

            if (product.Tracking == "None" ? identifier is not null :
                identifier is null
                    || !string.Equals(
                    identifier,
                    DeviceIdentifier.Normalize(
                    product.Tracking,
                    identifier),
                    StringComparison.Ordinal))
                return CartChanged();

            if (identifier is not null)
            {
                var available = connection.ExecuteScalar<long>(
                    TursoDb.CreateCommand(
                    transaction,
                    """
                    SELECT COUNT(*) FROM TechHubUnit WHERE Sku=@sku AND Tracking=@tracking
                        AND Identifier=@identifier AND SaleId IS NULL
                    """,
                    [("sku", product.Sku), ("tracking", product.Tracking), ("identifier", identifier)]));

                if (available != 1)
                    return CartChanged();
            }

            var expiry = product.WarrantyMonths == 0 ? null : StoreDay.Key(day.AddMonths((int)product.WarrantyMonths));

            lines.Add(
                new(
                product.Sku,
                product.Name,
                product.PriceMinor,
                pick.Quantity,
                product.Tracking,
                identifier,
                product.WarrantyMonths,
                expiry is null ? null : StoreDay.Key(day),
                expiry));
        }

        var total = lines.Sum(line => line.Quantity * line.PriceMinor);

        if (request.CashMinor < total)
            return Result<CheckoutPlan>.Failure(
                "SHORT_CASH",
                $"Cash is short by {(total - request.CashMinor) / 100m:N2}.");

        return Result<CheckoutPlan>.Success(new(day, StoreDay.Timestamp(now), lines, total));

        #endregion
    }

    private static Result<CheckoutPlan> CartChanged() =>
        Result<CheckoutPlan>.Failure("CART_CHANGED", "Stock or prices changed. Review the updated sale.");
}
