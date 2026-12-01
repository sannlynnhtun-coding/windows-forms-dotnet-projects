namespace DiagnosticLabPathology.Features.Healthcare.DiagnosticLabPathology;

public sealed class DiagnosticLabPathologyExecuteDiagnosticLabPathologyService
{
    private readonly DiagnosticLabPathologyTask _task;

    public DiagnosticLabPathologyExecuteDiagnosticLabPathologyService(DiagnosticLabPathologyTask task)
    {
        _task = task;
    }

    public Result<ExecuteDiagnosticLabPathologyResponse> ExecuteDiagnosticLabPathology(ExecuteDiagnosticLabPathologyRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
