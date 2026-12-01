namespace HospitalPatientManagement.Features.Healthcare.HospitalPatientManagement;

public sealed class HospitalPatientManagementExecuteHospitalPatientManagementService
{
    private readonly HospitalPatientManagementTask _task;

    public HospitalPatientManagementExecuteHospitalPatientManagementService(HospitalPatientManagementTask task)
    {
        _task = task;
    }

    public Result<ExecuteHospitalPatientManagementResponse> ExecuteHospitalPatientManagement(ExecuteHospitalPatientManagementRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
