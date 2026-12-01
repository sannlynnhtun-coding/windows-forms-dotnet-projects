using BloodBankDonor.Shared.Database;

namespace BloodBankDonor.Features.Healthcare.BloodBankDonor;

public sealed class BloodBankDonorShowBloodBankDonorService
{
    private readonly BloodBankDonorDatabase _database;

    public BloodBankDonorShowBloodBankDonorService(BloodBankDonorDatabase database)
    {
        _database = database;
    }

    public Result<ShowBloodBankDonorResponse> ShowBloodBankDonor(ShowBloodBankDonorRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<BloodBankDonorRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new BloodBankDonorRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowBloodBankDonorResponse>.Success(new ShowBloodBankDonorResponse(records));
    }
}
