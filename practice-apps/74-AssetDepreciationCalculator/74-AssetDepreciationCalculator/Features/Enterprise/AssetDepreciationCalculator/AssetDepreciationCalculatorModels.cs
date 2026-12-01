namespace AssetDepreciationCalculator.Features.Enterprise.AssetDepreciationCalculator;

public sealed record AssetDepreciationCalculatorRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowAssetDepreciationCalculatorRequest;

public sealed record ShowAssetDepreciationCalculatorResponse(
    IReadOnlyList<AssetDepreciationCalculatorRecordDto> Records);

public sealed record ExecuteAssetDepreciationCalculatorRequest(
    string RecordId,
    int Units);

public sealed record ExecuteAssetDepreciationCalculatorResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
