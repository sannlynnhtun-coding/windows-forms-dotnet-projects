using DiagnosticLabPathology.Shared.Database;

namespace DiagnosticLabPathology.Features.Healthcare.DiagnosticLabPathology;

public sealed class DiagnosticLabPathologyShowDiagnosticLabPathologyService
{
    private readonly DiagnosticLabPathologyDatabase _database;

    public DiagnosticLabPathologyShowDiagnosticLabPathologyService(DiagnosticLabPathologyDatabase database)
    {
        _database = database;
    }

    public Result<ShowDiagnosticLabPathologyResponse> ShowDiagnosticLabPathology(ShowDiagnosticLabPathologyRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<DiagnosticLabPathologyRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new DiagnosticLabPathologyRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowDiagnosticLabPathologyResponse>.Success(new ShowDiagnosticLabPathologyResponse(records));
    }
}
