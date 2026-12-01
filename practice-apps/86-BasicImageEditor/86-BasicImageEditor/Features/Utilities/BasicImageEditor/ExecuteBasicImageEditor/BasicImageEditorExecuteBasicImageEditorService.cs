namespace BasicImageEditor.Features.Utilities.BasicImageEditor;

public sealed class BasicImageEditorExecuteBasicImageEditorService
{
    private readonly BasicImageEditorTask _task;

    public BasicImageEditorExecuteBasicImageEditorService(BasicImageEditorTask task)
    {
        _task = task;
    }

    public Result<ExecuteBasicImageEditorResponse> ExecuteBasicImageEditor(ExecuteBasicImageEditorRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
