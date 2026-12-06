using Minesweeper.Features.Games.Minesweeper;
using Minesweeper.Shared.Database;

namespace Minesweeper;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<MinesweeperDatabase>();

        #endregion

        #region Minesweeper workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<Minesweeper.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<Minesweeper.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<MinesweeperForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<MinesweeperShowMinesweeperService>();

        services.AddTransient<MinesweeperTask>();

        services.AddTransient<MinesweeperExecuteMinesweeperService>();

        #endregion

        return services;
    }
}
