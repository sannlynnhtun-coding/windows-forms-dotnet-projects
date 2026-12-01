using TaskKanbanProject.Shared.Database;

namespace TaskKanbanProject.Features.Enterprise.TaskKanbanProject;

public sealed class TaskKanbanProjectShowTaskKanbanProjectService
{
    private readonly TaskKanbanProjectDatabase _database;

    public TaskKanbanProjectShowTaskKanbanProjectService(TaskKanbanProjectDatabase database)
    {
        _database = database;
    }

    public Result<ShowTaskKanbanProjectResponse> ShowTaskKanbanProject(ShowTaskKanbanProjectRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<TaskKanbanProjectRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new TaskKanbanProjectRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowTaskKanbanProjectResponse>.Success(new ShowTaskKanbanProjectResponse(records));
    }
}
