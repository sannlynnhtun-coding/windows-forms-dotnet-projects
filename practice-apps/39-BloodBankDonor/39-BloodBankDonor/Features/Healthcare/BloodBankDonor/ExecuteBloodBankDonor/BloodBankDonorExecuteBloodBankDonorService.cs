namespace BloodBankDonor.Features.Healthcare.BloodBankDonor;

public sealed class BloodBankDonorExecuteBloodBankDonorService
{
    private readonly BloodBankDonorTask _task;

    public BloodBankDonorExecuteBloodBankDonorService(BloodBankDonorTask task)
    {
        _task = task;
    }

    public Result<ExecuteBloodBankDonorResponse> ExecuteBloodBankDonor(ExecuteBloodBankDonorRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
