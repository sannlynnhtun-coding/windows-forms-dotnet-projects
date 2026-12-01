using CustomerRelationshipManagement.Shared.Database;

namespace CustomerRelationshipManagement.Features.Enterprise.CustomerRelationshipManagement;

public sealed class CustomerRelationshipManagementShowCustomerRelationshipManagementService
{
    private readonly CustomerRelationshipManagementDatabase _database;

    public CustomerRelationshipManagementShowCustomerRelationshipManagementService(CustomerRelationshipManagementDatabase database)
    {
        _database = database;
    }

    public Result<ShowCustomerRelationshipManagementResponse> ShowCustomerRelationshipManagement(ShowCustomerRelationshipManagementRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<CustomerRelationshipManagementRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new CustomerRelationshipManagementRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowCustomerRelationshipManagementResponse>.Success(new ShowCustomerRelationshipManagementResponse(records));
    }
}
