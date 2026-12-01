namespace SupermarketBilling.Features.Business.SupermarketCheckout;

public sealed class SupermarketCheckoutCompleteSupermarketSaleService
{
    private readonly SupermarketCheckoutSaleTask _saleTask;

    public SupermarketCheckoutCompleteSupermarketSaleService(SupermarketCheckoutSaleTask saleTask)
    {
        _saleTask = saleTask;
    }

    public Result<CompleteSupermarketSaleResponse> CompleteSupermarketSale(CompleteSupermarketSaleRequest request)
    {
        #region Execute sale task and return result

        var saleResult = _saleTask.ExecuteSale(request);
        if (saleResult.IsFailure)
            return saleResult;

        #endregion

        return saleResult;
    }
}
