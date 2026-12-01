using DoctorPrescriptionDosage.Shared.Database;

namespace DoctorPrescriptionDosage.Features.Healthcare.DoctorPrescriptionDosage;

public sealed class DoctorPrescriptionDosageShowDoctorPrescriptionDosageService
{
    private readonly DoctorPrescriptionDosageDatabase _database;

    public DoctorPrescriptionDosageShowDoctorPrescriptionDosageService(DoctorPrescriptionDosageDatabase database)
    {
        _database = database;
    }

    public Result<ShowDoctorPrescriptionDosageResponse> ShowDoctorPrescriptionDosage(ShowDoctorPrescriptionDosageRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<DoctorPrescriptionDosageRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new DoctorPrescriptionDosageRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowDoctorPrescriptionDosageResponse>.Success(new ShowDoctorPrescriptionDosageResponse(records));
    }
}
