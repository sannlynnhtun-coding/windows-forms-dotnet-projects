namespace WarehouseControl.Features.Reports.Balances;

public sealed class BalancesShowBalancesService(InventoryCatalog inventory)
{
    public Result<ShowBalancesResponse> ShowBalances(ShowBalancesRequest request)
    {
        #region Match products and locations against a current balance snapshot

        var result = inventory.Read();

        if (result.Data is not { } stock)
            return Result<ShowBalancesResponse>.Failure(result.Error!.Code, result.Error.Reason);

        var search = request.Product.Trim();
        var location = WarehouseRules.Normalize(request.Location);
        var rows = stock
            .Balances
            .Where(
            row => (location.Length == 0 || row.Bin == location)
            && (row.Product.Contains(search, StringComparison.OrdinalIgnoreCase)
                || row.Sku.Contains(search, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        return Result<ShowBalancesResponse>.Success(new(stock.Locations, rows, rows.Sum(row => row.Quantity)));

        #endregion
    }
}
