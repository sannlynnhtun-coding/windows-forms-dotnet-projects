using AssetDepreciationCalculator.Shared.Database;

namespace AssetDepreciationCalculator.Features.Enterprise.AssetDepreciationCalculator;

public sealed class AssetDepreciationCalculatorShowAssetDepreciationCalculatorService
{
    private readonly AssetDepreciationCalculatorDatabase _database;

    public AssetDepreciationCalculatorShowAssetDepreciationCalculatorService(AssetDepreciationCalculatorDatabase database)
    {
        _database = database;
    }

    public Result<ShowAssetDepreciationCalculatorResponse> ShowAssetDepreciationCalculator(ShowAssetDepreciationCalculatorRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<AssetDepreciationCalculatorRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new AssetDepreciationCalculatorRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowAssetDepreciationCalculatorResponse>.Success(new ShowAssetDepreciationCalculatorResponse(records));
    }
}
