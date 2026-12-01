using TaskKanbanProject.Features.Enterprise.TaskKanbanProject;

namespace TaskKanbanProject;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<TaskKanbanProjectForm>();
        Application.Run(form);
    }
}
