namespace AcademicReferenceCitation.Features.Education.AcademicReferenceCitation;

public sealed class AcademicReferenceCitationExecuteAcademicReferenceCitationService
{
    private readonly AcademicReferenceCitationTask _task;

    public AcademicReferenceCitationExecuteAcademicReferenceCitationService(AcademicReferenceCitationTask task)
    {
        _task = task;
    }

    public Result<ExecuteAcademicReferenceCitationResponse> ExecuteAcademicReferenceCitation(ExecuteAcademicReferenceCitationRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
