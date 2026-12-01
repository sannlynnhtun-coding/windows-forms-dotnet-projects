using UnitCurrencyTimezone.Shared.Database;

namespace UnitCurrencyTimezone.Features.Utilities.UnitCurrencyTimezone;

public sealed class UnitCurrencyTimezoneShowUnitCurrencyTimezoneService
{
    private readonly UnitCurrencyTimezoneDatabase _database;

    public UnitCurrencyTimezoneShowUnitCurrencyTimezoneService(UnitCurrencyTimezoneDatabase database)
    {
        _database = database;
    }

    public Result<ShowUnitCurrencyTimezoneResponse> ShowUnitCurrencyTimezone(ShowUnitCurrencyTimezoneRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<UnitCurrencyTimezoneRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new UnitCurrencyTimezoneRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowUnitCurrencyTimezoneResponse>.Success(new ShowUnitCurrencyTimezoneResponse(records));
    }
}
