using ScientificProgrammerCalculator.Shared.Database;

namespace ScientificProgrammerCalculator.Features.Utilities.ScientificProgrammerCalculator;

public sealed class ScientificProgrammerCalculatorShowScientificProgrammerCalculatorService
{
    private readonly ScientificProgrammerCalculatorDatabase _database;

    public ScientificProgrammerCalculatorShowScientificProgrammerCalculatorService(ScientificProgrammerCalculatorDatabase database)
    {
        _database = database;
    }

    public Result<ShowScientificProgrammerCalculatorResponse> ShowScientificProgrammerCalculator(ShowScientificProgrammerCalculatorRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<ScientificProgrammerCalculatorRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new ScientificProgrammerCalculatorRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowScientificProgrammerCalculatorResponse>.Success(new ShowScientificProgrammerCalculatorResponse(records));
    }
}
