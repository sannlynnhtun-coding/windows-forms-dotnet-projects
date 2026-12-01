using LoanEMICalculator.Shared.Database;

namespace LoanEMICalculator.Features.Enterprise.LoanEMICalculator;

public sealed class LoanEMICalculatorShowLoanEMICalculatorService
{
    private readonly LoanEMICalculatorDatabase _database;

    public LoanEMICalculatorShowLoanEMICalculatorService(LoanEMICalculatorDatabase database)
    {
        _database = database;
    }

    public Result<ShowLoanEMICalculatorResponse> ShowLoanEMICalculator(ShowLoanEMICalculatorRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<LoanEMICalculatorRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new LoanEMICalculatorRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowLoanEMICalculatorResponse>.Success(new ShowLoanEMICalculatorResponse(records));
    }
}
