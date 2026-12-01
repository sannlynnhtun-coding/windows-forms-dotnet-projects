namespace LabEquipmentAsset.Features.Education.LabEquipmentAsset;

public sealed class LabEquipmentAssetExecuteLabEquipmentAssetService
{
    private readonly LabEquipmentAssetTask _task;

    public LabEquipmentAssetExecuteLabEquipmentAssetService(LabEquipmentAssetTask task)
    {
        _task = task;
    }

    public Result<ExecuteLabEquipmentAssetResponse> ExecuteLabEquipmentAsset(ExecuteLabEquipmentAssetRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
