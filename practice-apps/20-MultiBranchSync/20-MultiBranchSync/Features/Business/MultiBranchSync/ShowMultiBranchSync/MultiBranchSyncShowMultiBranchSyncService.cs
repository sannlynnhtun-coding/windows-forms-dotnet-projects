using MultiBranchSync.Shared.Database;

namespace MultiBranchSync.Features.Business.MultiBranchSync;

public sealed class MultiBranchSyncShowMultiBranchSyncService
{
    private readonly MultiBranchSyncDatabase _database;

    public MultiBranchSyncShowMultiBranchSyncService(MultiBranchSyncDatabase database)
    {
        _database = database;
    }

    public Result<ShowMultiBranchSyncResponse> ShowMultiBranchSync(ShowMultiBranchSyncRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<MultiBranchSyncItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new MultiBranchSyncItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowMultiBranchSyncResponse>.Success(new ShowMultiBranchSyncResponse(items));
    }
}
