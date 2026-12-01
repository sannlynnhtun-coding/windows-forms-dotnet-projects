namespace UnitCurrencyTimezone.Features.Utilities.UnitCurrencyTimezone;

public sealed class UnitCurrencyTimezoneExecuteUnitCurrencyTimezoneService
{
    private readonly UnitCurrencyTimezoneTask _task;

    public UnitCurrencyTimezoneExecuteUnitCurrencyTimezoneService(UnitCurrencyTimezoneTask task)
    {
        _task = task;
    }

    public Result<ExecuteUnitCurrencyTimezoneResponse> ExecuteUnitCurrencyTimezone(ExecuteUnitCurrencyTimezoneRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
