namespace TaskKanbanProject.Features.Enterprise.TaskKanbanProject;

public sealed record TaskKanbanProjectRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowTaskKanbanProjectRequest;

public sealed record ShowTaskKanbanProjectResponse(
    IReadOnlyList<TaskKanbanProjectRecordDto> Records);

public sealed record ExecuteTaskKanbanProjectRequest(
    string RecordId,
    int Units);

public sealed record ExecuteTaskKanbanProjectResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
