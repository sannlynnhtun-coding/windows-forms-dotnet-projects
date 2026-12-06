namespace WarehouseControl.Features.Reports.History;

public sealed class HistoryShowHistoryService(MovementHistory history)
{
    public Result<ShowHistoryResponse> ShowHistory(ShowHistoryRequest request)
    {
        #region Match movement snapshots by product, reference, reason, bin or ID

        var result = history.Read(request.Kind);

        if (result.Data is not { } movements)
            return Result<ShowHistoryResponse>.Failure(result.Error!.Code, result.Error.Reason);

        var search = request.Search.Trim();
        var matches = movements
            .Where(
            movement =>
            new[] { movement.Number, movement.Sku, movement.Product, movement.Reference, movement.Reason }
                .Concat(movement.Changes.Select(change => change.Bin))
                .Any(value => value.Contains(search, StringComparison.OrdinalIgnoreCase)))
            .ToArray();

        return Result<ShowHistoryResponse>.Success(new(matches));

        #endregion
    }
}
