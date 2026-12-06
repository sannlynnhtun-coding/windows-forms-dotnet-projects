namespace WarehouseControl.Shared.Inventory;

internal static class MovementEligibility
{
    internal static Result<MovementReview> Prepare(
        SqliteConnection connection,
        SqliteTransaction transaction,
        MovementKind kind,
        MovementDraft draft,
        MovementInput input,
        Guid operationKey)
    {
        #region Read active records and compute the affected bin balances

        var product = connection.ExecuteScalar<string>(
            TursoDb.CreateCommand(
            transaction,
            """
            SELECT Name FROM DocklineProduct WHERE Sku=@sku AND Active=1
            """,
            [("sku", input.Sku)]));

        if (product is null)
            return Result<MovementReview>.Failure("PRODUCT", "Choose an active product.");

        if (input.From is not null && input.From == input.To)
            return Result<MovementReview>.Failure("SAME_BIN", "Choose a different destination location.");

        var changes = new List<BalanceChange>(2);

        foreach (var bin in new[] { input.From, input.To }.OfType<string>())
        {
            var balance = connection
                .ReadWarehouseRows(
                TursoDb.CreateCommand(
                transaction,
                """
                SELECT COALESCE(b.Quantity,0),COALESCE(b.Revision,0) FROM DocklineLocation l
                LEFT JOIN DocklineBalance b ON b.Bin=l.Code AND b.Sku=@sku WHERE l.Code=@bin AND l.Active=1
                """,
                [("sku", input.Sku), ("bin", bin)]),
                row => new BinBalance(row.GetInt64(0), row.GetInt64(1)))
                .SingleOrDefault();

            if (balance is null)
                return Result<MovementReview>.Failure("LOCATION", "Choose an active location.");

            var after = kind == MovementKind.Count
                ? input.Quantity
                : balance.Quantity + (bin == input.From ? -input.Quantity : input.Quantity);

            if (after < 0)
                return Result<MovementReview>.Failure(
                    "LOW_BALANCE",
                    $"Only {balance.Quantity:N0} units are available at {bin}.");

            if (kind == MovementKind.Count)
            {
                if (after == balance.Quantity)
                    return Result<MovementReview>.Failure(
                        "NO_CHANGE",
                        "The count matches on-hand stock. No adjustment is needed.");

                if (input.Reason.IsNullOrEmpty())
                    return Result<MovementReview>.Failure("REASON", "Enter the reason for the count adjustment.");
            }

            changes.Add(new(bin, balance.Quantity, after, balance.Revision));
        }

        return Result<MovementReview>.Success(new(operationKey, kind, draft, product, changes.AsReadOnly()));

        #endregion
    }

    private sealed record BinBalance(long Quantity, long Revision);
}
