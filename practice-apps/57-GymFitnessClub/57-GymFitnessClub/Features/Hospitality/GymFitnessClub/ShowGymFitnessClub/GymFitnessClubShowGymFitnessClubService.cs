using GymFitnessClub.Shared.Database;

namespace GymFitnessClub.Features.Hospitality.GymFitnessClub;

public sealed class GymFitnessClubShowGymFitnessClubService
{
    private readonly GymFitnessClubDatabase _database;

    public GymFitnessClubShowGymFitnessClubService(GymFitnessClubDatabase database)
    {
        _database = database;
    }

    public Result<ShowGymFitnessClubResponse> ShowGymFitnessClub(ShowGymFitnessClubRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<GymFitnessClubRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new GymFitnessClubRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowGymFitnessClubResponse>.Success(new ShowGymFitnessClubResponse(records));
    }
}
