using AcademicReferenceCitation.Shared.Database;

namespace AcademicReferenceCitation.Features.Education.AcademicReferenceCitation;

public sealed class AcademicReferenceCitationShowAcademicReferenceCitationService
{
    private readonly AcademicReferenceCitationDatabase _database;

    public AcademicReferenceCitationShowAcademicReferenceCitationService(AcademicReferenceCitationDatabase database)
    {
        _database = database;
    }

    public Result<ShowAcademicReferenceCitationResponse> ShowAcademicReferenceCitation(ShowAcademicReferenceCitationRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<AcademicReferenceCitationRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new AcademicReferenceCitationRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowAcademicReferenceCitationResponse>.Success(new ShowAcademicReferenceCitationResponse(records));
    }
}
