using VeterinaryClinicPatient.Shared.Database;

namespace VeterinaryClinicPatient.Features.Healthcare.VeterinaryClinicPatient;

public sealed class VeterinaryClinicPatientShowVeterinaryClinicPatientService
{
    private readonly VeterinaryClinicPatientDatabase _database;

    public VeterinaryClinicPatientShowVeterinaryClinicPatientService(VeterinaryClinicPatientDatabase database)
    {
        _database = database;
    }

    public Result<ShowVeterinaryClinicPatientResponse> ShowVeterinaryClinicPatient(ShowVeterinaryClinicPatientRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<VeterinaryClinicPatientRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new VeterinaryClinicPatientRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowVeterinaryClinicPatientResponse>.Success(new ShowVeterinaryClinicPatientResponse(records));
    }
}
