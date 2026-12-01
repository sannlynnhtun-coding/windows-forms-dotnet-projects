using VaccinationImmunizationTracker.Shared.Database;

namespace VaccinationImmunizationTracker.Features.Healthcare.VaccinationImmunizationTracker;

public sealed class VaccinationImmunizationTrackerShowVaccinationImmunizationTrackerService
{
    private readonly VaccinationImmunizationTrackerDatabase _database;

    public VaccinationImmunizationTrackerShowVaccinationImmunizationTrackerService(VaccinationImmunizationTrackerDatabase database)
    {
        _database = database;
    }

    public Result<ShowVaccinationImmunizationTrackerResponse> ShowVaccinationImmunizationTracker(ShowVaccinationImmunizationTrackerRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<VaccinationImmunizationTrackerRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new VaccinationImmunizationTrackerRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowVaccinationImmunizationTrackerResponse>.Success(new ShowVaccinationImmunizationTrackerResponse(records));
    }
}
