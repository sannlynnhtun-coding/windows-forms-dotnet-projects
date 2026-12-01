namespace DoctorPrescriptionDosage.Features.Healthcare.DoctorPrescriptionDosage;

public sealed class DoctorPrescriptionDosageExecuteDoctorPrescriptionDosageService
{
    private readonly DoctorPrescriptionDosageTask _task;

    public DoctorPrescriptionDosageExecuteDoctorPrescriptionDosageService(DoctorPrescriptionDosageTask task)
    {
        _task = task;
    }

    public Result<ExecuteDoctorPrescriptionDosageResponse> ExecuteDoctorPrescriptionDosage(ExecuteDoctorPrescriptionDosageRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
