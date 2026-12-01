namespace VaccinationImmunizationTracker.Features.Healthcare.VaccinationImmunizationTracker;

public sealed class VaccinationImmunizationTrackerExecuteVaccinationImmunizationTrackerService
{
    private readonly VaccinationImmunizationTrackerTask _task;

    public VaccinationImmunizationTrackerExecuteVaccinationImmunizationTrackerService(VaccinationImmunizationTrackerTask task)
    {
        _task = task;
    }

    public Result<ExecuteVaccinationImmunizationTrackerResponse> ExecuteVaccinationImmunizationTracker(ExecuteVaccinationImmunizationTrackerRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
