using HospitalPatientManagement.Shared.Database;

namespace HospitalPatientManagement.Features.Healthcare.HospitalPatientManagement;

public sealed class HospitalPatientManagementShowHospitalPatientManagementService
{
    private readonly HospitalPatientManagementDatabase _database;

    public HospitalPatientManagementShowHospitalPatientManagementService(HospitalPatientManagementDatabase database)
    {
        _database = database;
    }

    public Result<ShowHospitalPatientManagementResponse> ShowHospitalPatientManagement(ShowHospitalPatientManagementRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<HospitalPatientManagementRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new HospitalPatientManagementRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowHospitalPatientManagementResponse>.Success(new ShowHospitalPatientManagementResponse(records));
    }
}
