using LabEquipmentAsset.Shared.Database;

namespace LabEquipmentAsset.Features.Education.LabEquipmentAsset;

public sealed class LabEquipmentAssetShowLabEquipmentAssetService
{
    private readonly LabEquipmentAssetDatabase _database;

    public LabEquipmentAssetShowLabEquipmentAssetService(LabEquipmentAssetDatabase database)
    {
        _database = database;
    }

    public Result<ShowLabEquipmentAssetResponse> ShowLabEquipmentAsset(ShowLabEquipmentAssetRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<LabEquipmentAssetRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new LabEquipmentAssetRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowLabEquipmentAssetResponse>.Success(new ShowLabEquipmentAssetResponse(records));
    }
}
