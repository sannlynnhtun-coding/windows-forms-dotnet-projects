namespace ElectronicsStock.Features.Counter.Checkout;

internal static class CheckoutPersistence
{
    internal static Result<CheckoutResponse>? FindReceipt(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string attempt,
        string fingerprint)
    {
        #region Retrieve the original receipt for an exact replay

        var existing = connection
            .ReadStockRows(
            TursoDb.CreateCommand(
            transaction,
            """
            SELECT Id, Fingerprint, Operator, Day, TotalMinor, CashMinor, ChangeMinor
            FROM TechHubSale WHERE Attempt=@attempt
            """,
            [("attempt", attempt)]),
            row => new ExistingSale(
                row.GetInt64(0),
                row.GetString(1),
                row.GetString(2),
                row.GetString(3),
                row.GetInt64(4),
                row.GetInt64(5),
                row.GetInt64(6)))
            .SingleOrDefault();

        if (existing is null)
            return null;

        if (!string.Equals(existing.Fingerprint, fingerprint, StringComparison.Ordinal))
            return Result<CheckoutResponse>.Failure(
                "ATTEMPT_REUSED",
                "This payment attempt has already been used for another sale.");

        var lines = connection.ReadStockRows(
            TursoDb.CreateCommand(
            transaction,
            """
            SELECT Sku,Name,PriceMinor,Quantity,Tracking,Identifier,WarrantyMonths,WarrantyStart,WarrantyExpiry
            FROM TechHubSaleLine WHERE SaleId=@id ORDER BY Position
            """,
            [("id", existing.Id)]),
            row => new ReceiptLine(
                row.GetString(0),
                row.GetString(1),
                row.GetInt64(2),
                row.GetInt64(3),
                row.GetString(4),
                row.OptionalText(5),
                row.GetInt64(6),
                row.OptionalText(7),
                row.OptionalText(
                    8)));
        var receipt = new ReceiptHeader(
            existing.Id,
            existing.Operator,
            existing.Day,
            existing.TotalMinor,
            existing.CashMinor,
            existing.ChangeMinor);

        return Result<CheckoutResponse>.Success(new(receipt, lines));

        #endregion
    }

    internal static Result<CheckoutResponse> Save(
        SqliteConnection connection,
        SqliteTransaction transaction,
        CheckoutPlan plan,
        long cash,
        string attempt,
        string fingerprint,
        string operatorName)
    {
        #region Write the receipt and conditionally apply each stock movement

        var day = StoreDay.Key(plan.Day);
        var change = cash - plan.TotalMinor;
        var id = connection.ExecuteScalar<long>(
            TursoDb.CreateCommand(
            transaction,
            """
            INSERT INTO TechHubSale (Attempt,Fingerprint,Operator,PaidUtc,Day,TotalMinor,CashMinor,ChangeMinor)
            VALUES (@attempt,@fingerprint,@operator,@utc,@day,@total,@cash,@change) RETURNING Id
            """,
            [
                ("attempt", attempt), ("fingerprint", fingerprint), ("operator", operatorName), ("utc", plan.PaidUtc),
                ("day", day), ("total", plan.TotalMinor), ("cash", cash), ("change", change)
            ]));
        var position = 0;

        foreach (var line in plan.Lines)
        {
            var affected = line.Identifier is null
                ? connection.Execute(
                    TursoDb.CreateCommand(
                    transaction,
                    """
                    UPDATE TechHubProduct SET BulkStock=BulkStock-@quantity
                    WHERE Sku=@sku AND Active=1 AND Tracking='None' AND PriceMinor=@price AND BulkStock>=@quantity
                    """,
                    [("quantity", line.Quantity), ("sku", line.Sku), ("price", line.PriceMinor)]))
                : connection.Execute(
                    TursoDb.CreateCommand(
                    transaction,
                    """
                    UPDATE TechHubUnit SET SaleId=@id WHERE Tracking=@tracking AND Identifier=@identifier
                        AND Sku=@sku AND SaleId IS NULL
                    """,
                    [("id", id), ("tracking", line.Tracking), ("identifier", line.Identifier), ("sku", line.Sku)]));

            if (affected != 1)
                return Result<CheckoutResponse>.Failure("CART_CHANGED", "Stock changed. Review the updated sale.");

            connection.Execute(
                TursoDb.CreateCommand(
                transaction,
                """
                INSERT INTO TechHubSaleLine
                    (SaleId,Position,Sku,Name,PriceMinor,Quantity,Tracking,Identifier,WarrantyMonths,WarrantyStart,WarrantyExpiry)
                    VALUES (@id,@position,@sku,@name,@price,@quantity,@tracking,@identifier,@months,@start,@expiry)
                """,
                [
                    ("id", id), ("position", ++position), ("sku", line.Sku), ("name", line.Name),
                    ("price", line.PriceMinor), ("quantity", line.Quantity), ("tracking", line.Tracking),
                    ("identifier", line.Identifier), ("months", line.WarrantyMonths),
                    ("start", line.WarrantyStart), ("expiry", line.WarrantyExpiry)
                ]));

            connection.Execute(
                TursoDb.CreateCommand(
                transaction,
                """
                INSERT INTO TechHubMovement (Sku,Tracking,Identifier,Quantity,Operator,OccurredUtc,Day,SaleId,Event)
                    VALUES (@sku,@tracking,@identifier,@quantity,@operator,@utc,@day,@id,'Sold')
                """,
                [
                    ("sku", line.Sku), ("tracking", line.Tracking), ("identifier", line.Identifier), ("quantity", -line.Quantity),
                    ("operator", operatorName), ("utc", plan.PaidUtc), ("day", day), ("id", id)
                ]));
        }

        return Result<CheckoutResponse>.Success(
            new(new(id, operatorName, day, plan.TotalMinor, cash, change), plan.Lines));

        #endregion
    }

    private sealed record ExistingSale(
        long Id,
        string Fingerprint,
        string Operator,
        string Day,
        long TotalMinor,
        long CashMinor,
        long ChangeMinor);
}
