using TaskKanbanProject.Features.Enterprise.TaskKanbanProject;
using TaskKanbanProject.Shared.Database;

namespace TaskKanbanProject;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<TaskKanbanProjectDatabase>();

        #endregion

        #region TaskKanbanProject workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<TaskKanbanProject.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<TaskKanbanProject.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<TaskKanbanProjectForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<TaskKanbanProjectShowTaskKanbanProjectService>();

        services.AddTransient<TaskKanbanProjectTask>();

        services.AddTransient<TaskKanbanProjectExecuteTaskKanbanProjectService>();

        #endregion

        return services;
    }
}
