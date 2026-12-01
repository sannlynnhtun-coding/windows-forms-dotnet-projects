using SalonBeautyParlor.Shared.Database;

namespace SalonBeautyParlor.Features.Hospitality.SalonBeautyParlor;

public sealed class SalonBeautyParlorShowSalonBeautyParlorService
{
    private readonly SalonBeautyParlorDatabase _database;

    public SalonBeautyParlorShowSalonBeautyParlorService(SalonBeautyParlorDatabase database)
    {
        _database = database;
    }

    public Result<ShowSalonBeautyParlorResponse> ShowSalonBeautyParlor(ShowSalonBeautyParlorRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<SalonBeautyParlorRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new SalonBeautyParlorRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowSalonBeautyParlorResponse>.Success(new ShowSalonBeautyParlorResponse(records));
    }
}
