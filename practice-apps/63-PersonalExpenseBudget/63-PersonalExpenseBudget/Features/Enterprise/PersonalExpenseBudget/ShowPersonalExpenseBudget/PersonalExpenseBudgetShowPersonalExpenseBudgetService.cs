using PersonalExpenseBudget.Shared.Database;

namespace PersonalExpenseBudget.Features.Enterprise.PersonalExpenseBudget;

public sealed class PersonalExpenseBudgetShowPersonalExpenseBudgetService
{
    private readonly PersonalExpenseBudgetDatabase _database;

    public PersonalExpenseBudgetShowPersonalExpenseBudgetService(PersonalExpenseBudgetDatabase database)
    {
        _database = database;
    }

    public Result<ShowPersonalExpenseBudgetResponse> ShowPersonalExpenseBudget(ShowPersonalExpenseBudgetRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<PersonalExpenseBudgetRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new PersonalExpenseBudgetRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowPersonalExpenseBudgetResponse>.Success(new ShowPersonalExpenseBudgetResponse(records));
    }
}
