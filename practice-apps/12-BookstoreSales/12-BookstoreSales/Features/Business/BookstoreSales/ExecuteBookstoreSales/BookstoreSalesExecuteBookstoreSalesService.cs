namespace BookstoreSales.Features.Business.BookstoreSales;

public sealed class BookstoreSalesExecuteBookstoreSalesService
{
    private readonly BookstoreSalesTask _task;

    public BookstoreSalesExecuteBookstoreSalesService(BookstoreSalesTask task)
    {
        _task = task;
    }

    public Result<ExecuteBookstoreSalesResponse> ExecuteBookstoreSales(ExecuteBookstoreSalesRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
