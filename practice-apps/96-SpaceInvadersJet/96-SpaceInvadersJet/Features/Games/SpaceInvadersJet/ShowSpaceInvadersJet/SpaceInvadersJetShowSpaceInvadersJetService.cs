using SpaceInvadersJet.Shared.Database;

namespace SpaceInvadersJet.Features.Games.SpaceInvadersJet;

public sealed class SpaceInvadersJetShowSpaceInvadersJetService
{
    private readonly SpaceInvadersJetDatabase _database;

    public SpaceInvadersJetShowSpaceInvadersJetService(SpaceInvadersJetDatabase database)
    {
        _database = database;
    }

    public Result<ShowSpaceInvadersJetResponse> ShowSpaceInvadersJet(ShowSpaceInvadersJetRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<SpaceInvadersJetRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new SpaceInvadersJetRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowSpaceInvadersJetResponse>.Success(new ShowSpaceInvadersJetResponse(records));
    }
}
