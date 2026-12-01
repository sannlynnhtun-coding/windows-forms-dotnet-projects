namespace GroceryScanner.Features.Business.GroceryScanner;

public sealed class GroceryScannerExecuteGroceryScannerService
{
    private readonly GroceryScannerTask _task;

    public GroceryScannerExecuteGroceryScannerService(GroceryScannerTask task)
    {
        _task = task;
    }

    public Result<ExecuteGroceryScannerResponse> ExecuteGroceryScanner(ExecuteGroceryScannerRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
