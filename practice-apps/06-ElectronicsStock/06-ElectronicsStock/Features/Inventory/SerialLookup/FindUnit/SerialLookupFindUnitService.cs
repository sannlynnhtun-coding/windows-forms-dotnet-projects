namespace ElectronicsStock.Features.Inventory.SerialLookup;

public sealed class SerialLookupFindUnitService(
    ElectronicsStockDatabase database,
    TechHubSession session,
    TimeProvider clock)
{
    public Result<FindUnitResponse> FindUnit(FindUnitRequest request)
    {
        #region Validate the identifier and read its immutable sale history

        if (!session.CanOperate)
            return Result<FindUnitResponse>.Failure("SIGN_IN", "Sign in to look up a device.");

        var identifier = DeviceIdentifier.Normalize(request.Tracking, request.Identifier);

        if (identifier is null)
            return Result<FindUnitResponse>.Failure("FORMAT", $"Enter a valid {request.Tracking} identifier.");

        try
        {
            using var connection = database.Open();
            using var transaction = connection.BeginTransaction();
            var parameters = new (string, object?)[] { ("tracking", request.Tracking), ("identifier", identifier) };
            var row = connection
                .ReadStockRows(
                TursoDb.CreateCommand(
                transaction,
                """
                SELECT u.Sku, COALESCE(l.Name,p.Name) AS Product, u.SaleId, s.Day AS SaleDay,
                    l.WarrantyMonths, l.WarrantyStart, l.WarrantyExpiry
                FROM TechHubUnit u JOIN TechHubProduct p ON p.Sku=u.Sku
                LEFT JOIN TechHubSale s ON s.Id=u.SaleId
                LEFT JOIN TechHubSaleLine l ON l.SaleId=u.SaleId AND l.Tracking=u.Tracking AND l.Identifier=u.Identifier
                WHERE u.Tracking=@tracking AND u.Identifier=@identifier
                """,
                parameters),
                record => new UnitRow(
                    record.GetString(0),
                    record.GetString(1),
                    record.OptionalInteger(
                    2),
                    record.OptionalText(3),
                    record.OptionalInteger(4),
                    record.OptionalText(5),
                    record.OptionalText(6)))
                .SingleOrDefault();

            if (row is null)
                return Result<FindUnitResponse>.Failure("NOT_FOUND", "No unit matches that identifier.");

            var history = connection.ReadStockRows(
                TursoDb.CreateCommand(
                transaction,
                """
                SELECT Event, Day, Operator, SaleId FROM TechHubMovement
                WHERE Tracking=@tracking AND Identifier=@identifier ORDER BY Id
                """,
                parameters),
                record => new DeviceHistory(
                    record.GetString(0),
                    record.GetString(1),
                    record.GetString(2),
                    record.OptionalInteger(3)));
            var start = ReadDate(row.WarrantyStart);
            var expiry = ReadDate(row.WarrantyExpiry);
            var status = expiry is not { } end ? null : StoreDay.From(clock.GetUtcNow()) < end ? "Active" : "Expired";

            return Result<FindUnitResponse>.Success(
                new(
                row.Sku,
                row.Product,
                request.Tracking,
                identifier,
                row.SaleId,
                row.SaleDay,
                row.WarrantyMonths,
                start,
                expiry,
                status,
                history));
        }
        catch (SqliteException error)
        {
            Trace.TraceError(
                "FindUnit failed for tracking type {0}. Provider code {1}",
                request.Tracking,
                error.SqliteErrorCode);

            return Result<FindUnitResponse>.Failure("LOOKUP", "The device history could not be loaded. Try again.");
        }

        #endregion
    }

    private static DateOnly? ReadDate(string? value) =>
        value is null ? null : DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private sealed record UnitRow(
        string Sku,
        string Product,
        long? SaleId,
        string? SaleDay,
        long? WarrantyMonths,
        string? WarrantyStart,
        string? WarrantyExpiry);
}
