using EyeClinicOptical.Shared.Database;

namespace EyeClinicOptical.Features.Healthcare.EyeClinicOptical;

public sealed class EyeClinicOpticalShowEyeClinicOpticalService
{
    private readonly EyeClinicOpticalDatabase _database;

    public EyeClinicOpticalShowEyeClinicOpticalService(EyeClinicOpticalDatabase database)
    {
        _database = database;
    }

    public Result<ShowEyeClinicOpticalResponse> ShowEyeClinicOptical(ShowEyeClinicOpticalRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<EyeClinicOpticalRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new EyeClinicOpticalRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowEyeClinicOpticalResponse>.Success(new ShowEyeClinicOpticalResponse(records));
    }
}
