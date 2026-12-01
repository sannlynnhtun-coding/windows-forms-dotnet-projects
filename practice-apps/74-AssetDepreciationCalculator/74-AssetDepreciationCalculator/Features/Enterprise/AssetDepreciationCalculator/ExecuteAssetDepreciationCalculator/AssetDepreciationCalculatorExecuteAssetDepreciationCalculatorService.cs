namespace AssetDepreciationCalculator.Features.Enterprise.AssetDepreciationCalculator;

public sealed class AssetDepreciationCalculatorExecuteAssetDepreciationCalculatorService
{
    private readonly AssetDepreciationCalculatorTask _task;

    public AssetDepreciationCalculatorExecuteAssetDepreciationCalculatorService(AssetDepreciationCalculatorTask task)
    {
        _task = task;
    }

    public Result<ExecuteAssetDepreciationCalculatorResponse> ExecuteAssetDepreciationCalculator(ExecuteAssetDepreciationCalculatorRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
