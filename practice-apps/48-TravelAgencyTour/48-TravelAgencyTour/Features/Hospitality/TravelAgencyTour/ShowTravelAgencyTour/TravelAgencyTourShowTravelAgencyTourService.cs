using TravelAgencyTour.Shared.Database;

namespace TravelAgencyTour.Features.Hospitality.TravelAgencyTour;

public sealed class TravelAgencyTourShowTravelAgencyTourService
{
    private readonly TravelAgencyTourDatabase _database;

    public TravelAgencyTourShowTravelAgencyTourService(TravelAgencyTourDatabase database)
    {
        _database = database;
    }

    public Result<ShowTravelAgencyTourResponse> ShowTravelAgencyTour(ShowTravelAgencyTourRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<TravelAgencyTourRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new TravelAgencyTourRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowTravelAgencyTourResponse>.Success(new ShowTravelAgencyTourResponse(records));
    }
}
