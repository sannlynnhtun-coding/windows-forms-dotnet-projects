namespace VeterinaryClinicPatient.Features.Healthcare.VeterinaryClinicPatient;

public sealed class VeterinaryClinicPatientExecuteVeterinaryClinicPatientService
{
    private readonly VeterinaryClinicPatientTask _task;

    public VeterinaryClinicPatientExecuteVeterinaryClinicPatientService(VeterinaryClinicPatientTask task)
    {
        _task = task;
    }

    public Result<ExecuteVeterinaryClinicPatientResponse> ExecuteVeterinaryClinicPatient(ExecuteVeterinaryClinicPatientRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
