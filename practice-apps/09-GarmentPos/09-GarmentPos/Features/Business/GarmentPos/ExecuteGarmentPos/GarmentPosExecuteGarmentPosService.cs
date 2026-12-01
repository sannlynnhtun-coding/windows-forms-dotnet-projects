namespace GarmentPos.Features.Business.GarmentPos;

public sealed class GarmentPosExecuteGarmentPosService
{
    private readonly GarmentPosTask _task;

    public GarmentPosExecuteGarmentPosService(GarmentPosTask task)
    {
        _task = task;
    }

    public Result<ExecuteGarmentPosResponse> ExecuteGarmentPos(ExecuteGarmentPosRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
