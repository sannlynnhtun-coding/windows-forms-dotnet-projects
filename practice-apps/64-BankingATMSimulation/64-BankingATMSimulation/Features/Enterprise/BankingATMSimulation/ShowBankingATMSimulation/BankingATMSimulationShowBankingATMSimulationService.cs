using BankingATMSimulation.Shared.Database;

namespace BankingATMSimulation.Features.Enterprise.BankingATMSimulation;

public sealed class BankingATMSimulationShowBankingATMSimulationService
{
    private readonly BankingATMSimulationDatabase _database;

    public BankingATMSimulationShowBankingATMSimulationService(BankingATMSimulationDatabase database)
    {
        _database = database;
    }

    public Result<ShowBankingATMSimulationResponse> ShowBankingATMSimulation(ShowBankingATMSimulationRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<BankingATMSimulationRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new BankingATMSimulationRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowBankingATMSimulationResponse>.Success(new ShowBankingATMSimulationResponse(records));
    }
}
