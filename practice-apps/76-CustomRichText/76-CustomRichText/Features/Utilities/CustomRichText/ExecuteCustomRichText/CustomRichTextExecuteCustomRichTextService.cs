namespace CustomRichText.Features.Utilities.CustomRichText;

public sealed class CustomRichTextExecuteCustomRichTextService
{
    private readonly CustomRichTextTask _task;

    public CustomRichTextExecuteCustomRichTextService(CustomRichTextTask task)
    {
        _task = task;
    }

    public Result<ExecuteCustomRichTextResponse> ExecuteCustomRichText(ExecuteCustomRichTextRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
