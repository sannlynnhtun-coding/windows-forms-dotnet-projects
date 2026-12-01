namespace HealthInsuranceClaim.Features.Healthcare.HealthInsuranceClaim;

public sealed class HealthInsuranceClaimExecuteHealthInsuranceClaimService
{
    private readonly HealthInsuranceClaimTask _task;

    public HealthInsuranceClaimExecuteHealthInsuranceClaimService(HealthInsuranceClaimTask task)
    {
        _task = task;
    }

    public Result<ExecuteHealthInsuranceClaimResponse> ExecuteHealthInsuranceClaim(ExecuteHealthInsuranceClaimRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
