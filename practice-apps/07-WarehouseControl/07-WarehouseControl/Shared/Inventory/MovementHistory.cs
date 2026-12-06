namespace WarehouseControl.Shared.Inventory;

public sealed class MovementHistory(WarehouseControlDatabase database, WarehouseSession session)
{
    public Result<IReadOnlyList<PostedMovement>> Read(MovementKind? kind = null, int limit = -1)
    {
        #region Read one chronological entry per movement with its ordered balance changes

        if (!session.CanOperate)
            return Result<IReadOnlyList<PostedMovement>>.Failure("SIGN_IN", "Sign in to view movement history.");

        using var connection = database.Open();
        var rows = connection.ReadWarehouseRows(
            TursoDb.CreateCommand(
            null,
            """
            WITH filtered AS (
                SELECT Id,Kind,Sku,Product,Quantity,Reference,Reason,Operator,Day,PostedUtc
                FROM DocklineMovement WHERE (@kind IS NULL OR Kind=@kind) ORDER BY Id DESC LIMIT @limit
            )
            SELECT m.Id,m.Kind,m.Sku,m.Product,m.Quantity,m.Reference,m.Reason,m.Operator,m.Day,m.PostedUtc,
                   c.Bin,c.BeforeQuantity,c.AfterQuantity
            FROM filtered m JOIN DocklineChange c ON c.MovementId=m.Id
            ORDER BY m.Id DESC,c.Position
            """,
            [("kind", kind?.ToString()), ("limit", limit)]),
            row => (Movement: LedgerPersistence.ReadHeader(row),
                Change: new BalanceChange(row.GetString(10), row.GetInt64(11), row.GetInt64(12), 0)));

        return Result<IReadOnlyList<PostedMovement>>.Success(
            rows
            .GroupBy(row => row.Movement.Id)
            .Select(group => group.First().Movement with { Changes = group.Select(row => row.Change).ToArray() })
            .ToArray());

        #endregion
    }
}
