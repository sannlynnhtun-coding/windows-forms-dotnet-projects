namespace ElectronicsStock.Features.Inventory.Intake;

public sealed class IntakeReceiveStockService(
    ElectronicsStockDatabase database,
    TechHubSession session,
    TimeProvider clock)
{
    public Result<ReceiveStockResponse> ReceiveStock(ReceiveStockRequest request)
    {
        #region Check operator and load the SKU under the write transaction

        if (!session.CanOperate)
            return Result<ReceiveStockResponse>.Failure("SIGN_IN", "Sign in to receive stock.");

        try
        {
            using var connection = database.Open();
            using var transaction = connection.BeginTransaction();
            var product = StockCatalog.Find(connection, transaction, request.Sku);

            if (product is null || product.Active == 0)
                return Result<ReceiveStockResponse>.Failure("PRODUCT", "Choose an active product.");

            #region Validate the input and reject identifiers already in the ledger

            var validation = IntakeValidation.Validate(product, request);

            if (validation.Data is not { } identifiers)
                return Result<ReceiveStockResponse>.Failure(validation.Error!.Code, validation.Error.Reason);

            foreach (var identifier in identifiers)
            {
                var exists = connection.ExecuteScalar<long>(
                    TursoDb.CreateCommand(
                    transaction,
                    """
                    SELECT COUNT(*) FROM TechHubUnit WHERE Tracking=@tracking AND Identifier=@identifier
                    """,
                    [("tracking", product.Tracking), ("identifier", identifier)]));

                if (exists > 0)
                    return Result<ReceiveStockResponse>.Failure(
                        "DUPLICATE",
                        $"Duplicate identifier {identifier}. No stock was received.");
            }

            #endregion

            #region Save the stock and its history together

            var bulk = product.Tracking == "None";
            var quantity = bulk ? request.Quantity : identifiers.Length;
            var now = clock.GetUtcNow();
            var day = StoreDay.Key(StoreDay.From(now));
            var utc = StoreDay.Timestamp(now);

            if (bulk)
            {
                connection.Execute(
                    TursoDb.CreateCommand(
                    transaction,
                    """
                    UPDATE TechHubProduct SET BulkStock=BulkStock+@quantity WHERE Sku=@sku
                    """,
                    [("quantity", quantity), ("sku", product.Sku)]));

                WriteMovement(connection, transaction, product, null, quantity, utc, day);
            }
            else
            {
                foreach (var identifier in identifiers)
                {
                    connection.Execute(
                        TursoDb.CreateCommand(
                        transaction,
                        """
                        INSERT INTO TechHubUnit (Tracking, Identifier, Sku) VALUES (@tracking,@identifier,@sku)
                        """,
                        [("tracking", product.Tracking), ("identifier", identifier), ("sku", product.Sku)]));

                    WriteMovement(connection, transaction, product, identifier, 1, utc, day);
                }
            }

            transaction.Commit();

            Trace.TraceInformation("ReceiveStock committed {0} units for {1} on {2}", quantity, product.Sku, day);

            return Result<ReceiveStockResponse>.Success(new(product.Name, quantity, product.Available + quantity));

            #endregion
        }
        catch (SqliteException error)
        {
            Trace.TraceError("ReceiveStock failed for SKU {0}. Provider code {1}", request.Sku, error.SqliteErrorCode);

            return Result<ReceiveStockResponse>.Failure(
                "STOCK_WRITE",
                "Stock could not be saved. Refresh availability before trying again.");
        }

        #endregion
    }

    private void WriteMovement(
        SqliteConnection connection,
        SqliteTransaction transaction,
        StockProduct product,
        string? identifier,
        long quantity,
        string utc,
        string day)
    {
        connection.Execute(
            TursoDb.CreateCommand(
            transaction,
            """
            INSERT INTO TechHubMovement (Sku,Tracking,Identifier,Quantity,Operator,OccurredUtc,Day,Event)
                VALUES (@sku,@tracking,@identifier,@quantity,@operator,@utc,@day,'Received into stock')
            """,
            [
                ("sku", product.Sku), ("tracking", product.Tracking), ("identifier", identifier),
                ("quantity", quantity), ("operator", session.Name), ("utc", utc), ("day", day)
            ]));
    }
}
