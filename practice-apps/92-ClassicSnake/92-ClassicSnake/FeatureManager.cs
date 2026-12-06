using ClassicSnake.Features.Games.ClassicSnake;
using ClassicSnake.Shared.Database;

namespace ClassicSnake;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<ClassicSnakeDatabase>();

        #endregion

        #region ClassicSnake workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<ClassicSnake.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<ClassicSnake.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<ClassicSnakeForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<ClassicSnakeShowClassicSnakeService>();

        services.AddTransient<ClassicSnakeTask>();

        services.AddTransient<ClassicSnakeExecuteClassicSnakeService>();

        #endregion

        return services;
    }
}
