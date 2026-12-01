namespace AccountingLedgerBookkeeping.Features.Enterprise.AccountingLedgerBookkeeping;

public sealed class AccountingLedgerBookkeepingExecuteAccountingLedgerBookkeepingService
{
    private readonly AccountingLedgerBookkeepingTask _task;

    public AccountingLedgerBookkeepingExecuteAccountingLedgerBookkeepingService(AccountingLedgerBookkeepingTask task)
    {
        _task = task;
    }

    public Result<ExecuteAccountingLedgerBookkeepingResponse> ExecuteAccountingLedgerBookkeeping(ExecuteAccountingLedgerBookkeepingRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
