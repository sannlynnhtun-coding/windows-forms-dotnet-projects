namespace LabEquipmentAsset.Features.Education.LabEquipmentAsset;

public sealed record LabEquipmentAssetRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowLabEquipmentAssetRequest;

public sealed record ShowLabEquipmentAssetResponse(
    IReadOnlyList<LabEquipmentAssetRecordDto> Records);

public sealed record ExecuteLabEquipmentAssetRequest(
    string RecordId,
    int Units);

public sealed record ExecuteLabEquipmentAssetResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
