using PasswordManagerGenerator.Shared.Database;

namespace PasswordManagerGenerator.Features.Utilities.PasswordManagerGenerator;

public sealed class PasswordManagerGeneratorShowPasswordManagerGeneratorService
{
    private readonly PasswordManagerGeneratorDatabase _database;

    public PasswordManagerGeneratorShowPasswordManagerGeneratorService(PasswordManagerGeneratorDatabase database)
    {
        _database = database;
    }

    public Result<ShowPasswordManagerGeneratorResponse> ShowPasswordManagerGenerator(ShowPasswordManagerGeneratorRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<PasswordManagerGeneratorRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new PasswordManagerGeneratorRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowPasswordManagerGeneratorResponse>.Success(new ShowPasswordManagerGeneratorResponse(records));
    }
}
