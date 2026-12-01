namespace TaskKanbanProject.Features.Enterprise.TaskKanbanProject;

public sealed class TaskKanbanProjectExecuteTaskKanbanProjectService
{
    private readonly TaskKanbanProjectTask _task;

    public TaskKanbanProjectExecuteTaskKanbanProjectService(TaskKanbanProjectTask task)
    {
        _task = task;
    }

    public Result<ExecuteTaskKanbanProjectResponse> ExecuteTaskKanbanProject(ExecuteTaskKanbanProjectRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
