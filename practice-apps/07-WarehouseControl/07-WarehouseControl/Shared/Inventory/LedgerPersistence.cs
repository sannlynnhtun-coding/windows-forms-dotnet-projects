namespace WarehouseControl.Shared.Inventory;

internal static class LedgerPersistence
{
    internal static (string Fingerprint, PostedMovement Movement)? FindAttempt(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string key)
    {
        #region Read the committed snapshot for a retry

        var matched = connection
            .ReadWarehouseRows(
            TursoDb.CreateCommand(
            transaction,
            """
            SELECT Id,Kind,Sku,Product,Quantity,Reference,Reason,Operator,Day,PostedUtc,Fingerprint
            FROM DocklineMovement WHERE OperationKey=@key
            """,
            [("key", key)]),
            row => new
            {
                Header = ReadHeader(row),
                Fingerprint = row.GetString(10)
            })
            .SingleOrDefault();

        if (matched is null)
            return null;

        var changes = connection.ReadWarehouseRows(
            TursoDb.CreateCommand(
            transaction,
            """
            SELECT Bin,BeforeQuantity,AfterQuantity FROM DocklineChange WHERE MovementId=@id ORDER BY Position
            """,
            [("id", matched.Header.Id)]),
            row => new BalanceChange(row.GetString(0), row.GetInt64(1), row.GetInt64(2), 0));

        return (matched.Fingerprint, matched.Header with
        {
            Changes = changes
        });

        #endregion
    }

    internal static Result<PostedMovement> Save(
        SqliteConnection connection,
        SqliteTransaction transaction,
        MovementReview review,
        MovementInput input,
        string operatorName,
        string fingerprint,
        DateTimeOffset timestamp)
    {
        #region Apply every conditional balance change, then append the ledger

        foreach (var change in review.Changes)
        {
            var changed = change.Revision == 0
                ? connection.Execute(
                    TursoDb.CreateCommand(
                    transaction,
                    """
                    INSERT INTO DocklineBalance (Sku,Bin,Quantity,Revision) VALUES (@sku,@bin,@after,1)
                    ON CONFLICT(Sku,Bin) DO NOTHING
                    """,
                    [("sku", input.Sku), ("bin", change.Bin), ("after", change.After)]))
                : connection.Execute(
                    TursoDb.CreateCommand(
                    transaction,
                    """
                    UPDATE DocklineBalance SET Quantity=@after,Revision=Revision+1
                    WHERE Sku=@sku AND Bin=@bin AND Quantity=@before AND Revision=@revision
                    """,
                    [
                        ("sku", input.Sku), ("bin", change.Bin), ("after", change.After),
                        ("before", change.Before), ("revision", change.Revision)
                    ]));

            if (changed != 1)
                return Result<PostedMovement>.Failure(
                    "STOCK_CHANGED",
                    "A bin changed during posting. Review the movement again.");
        }

        var day = WarehouseRules.DayKey(WarehouseRules.BusinessDate(timestamp));
        var utc = WarehouseRules.Timestamp(timestamp);
        var quantity = review.Kind switch
        {
            MovementKind.Count => review.Changes[0].After - review.Changes[0].Before,
            MovementKind.Issue => -input.Quantity,
            _ => input.Quantity
        };
        var id = connection.ExecuteScalar<long>(
            TursoDb.CreateCommand(
            transaction,
            """
            INSERT INTO DocklineMovement (OperationKey,Fingerprint,Kind,Sku,Product,Quantity,Reference,Reason,Operator,PostedUtc,Day)
            VALUES (@key,@fingerprint,@kind,@sku,@product,@quantity,@reference,@reason,@operator,@utc,@day)
            RETURNING Id
            """,
            [
                ("key", review.OperationKey.ToString("N")), ("fingerprint", fingerprint), ("kind", review.Kind.ToString()),
                ("sku", input.Sku), ("product", review.Product), ("quantity", quantity), ("reference", input.Reference),
                ("reason", input.Reason), ("operator", operatorName), ("utc", utc), ("day", day)
            ]));
        var position = 0;

        foreach (var change in review.Changes)
        {
            connection.Execute(
                TursoDb.CreateCommand(
                transaction,
                """
                INSERT INTO DocklineChange (MovementId,Position,Bin,BeforeQuantity,AfterQuantity)
                    VALUES (@id,@position,@bin,@before,@after)
                """,
                [
                    ("id", id), ("position", ++position), ("bin", change.Bin), ("before", change.Before), ("after", change.After)
                ]));
        }

        return Result<PostedMovement>.Success(
            new(
            id,
            review.Kind,
            input.Sku,
            review.Product,
            quantity,
            input.Reference,
            input.Reason,
            operatorName,
            day,
            utc,
            review.Changes.Select(change => change with { Revision = 0 }).ToArray()));

        #endregion
    }

    internal static PostedMovement ReadHeader(IDataRecord row) => new(
        row.GetInt64(0),
        Enum.Parse<MovementKind>(row.GetString(1)),
        row.GetString(2),
        row.GetString(3),
        row.GetInt64(4),
        row.GetString(5),
        row.GetString(6),
        row.GetString(7),
        row.GetString(8),
        row.GetString(9),
        []);
}
