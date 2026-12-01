using HardwareCPUMonitor.Shared.Database;

namespace HardwareCPUMonitor.Features.Utilities.HardwareCPUMonitor;

public sealed class HardwareCPUMonitorShowHardwareCPUMonitorService
{
    private readonly HardwareCPUMonitorDatabase _database;

    public HardwareCPUMonitorShowHardwareCPUMonitorService(HardwareCPUMonitorDatabase database)
    {
        _database = database;
    }

    public Result<ShowHardwareCPUMonitorResponse> ShowHardwareCPUMonitor(ShowHardwareCPUMonitorRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<HardwareCPUMonitorRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new HardwareCPUMonitorRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowHardwareCPUMonitorResponse>.Success(new ShowHardwareCPUMonitorResponse(records));
    }
}
