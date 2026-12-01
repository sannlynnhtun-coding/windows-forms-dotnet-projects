namespace HardwareBilling.Features.Business.HardwareBilling;

public sealed class HardwareBillingCompleteHardwareSaleService
{
    private readonly HardwareBillingSaleTask _saleTask;

    public HardwareBillingCompleteHardwareSaleService(HardwareBillingSaleTask saleTask)
    {
        _saleTask = saleTask;
    }

    public Result<CompleteHardwareSaleResponse> CompleteHardwareSale(CompleteHardwareSaleRequest request)
    {
        #region Execute hardware sale task

        var saleResult = _saleTask.ExecuteSale(request);
        if (saleResult.IsFailure)
            return saleResult;

        #endregion

        return saleResult;
    }
}
