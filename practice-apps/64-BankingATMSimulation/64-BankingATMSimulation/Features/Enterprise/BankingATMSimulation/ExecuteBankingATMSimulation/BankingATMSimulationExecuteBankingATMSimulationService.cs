namespace BankingATMSimulation.Features.Enterprise.BankingATMSimulation;

public sealed class BankingATMSimulationExecuteBankingATMSimulationService
{
    private readonly BankingATMSimulationTask _task;

    public BankingATMSimulationExecuteBankingATMSimulationService(BankingATMSimulationTask task)
    {
        _task = task;
    }

    public Result<ExecuteBankingATMSimulationResponse> ExecuteBankingATMSimulation(ExecuteBankingATMSimulationRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
