namespace ScholarshipFinancialAid.Features.Education.ScholarshipFinancialAid;

public sealed class ScholarshipFinancialAidExecuteScholarshipFinancialAidService
{
    private readonly ScholarshipFinancialAidTask _task;

    public ScholarshipFinancialAidExecuteScholarshipFinancialAidService(ScholarshipFinancialAidTask task)
    {
        _task = task;
    }

    public Result<ExecuteScholarshipFinancialAidResponse> ExecuteScholarshipFinancialAid(ExecuteScholarshipFinancialAidRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
