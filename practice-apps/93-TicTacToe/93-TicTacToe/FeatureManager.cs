using TicTacToe.Features.Games.TicTacToe;
using TicTacToe.Shared.Database;

namespace TicTacToe;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<TicTacToeDatabase>();

        #endregion

        #region TicTacToe workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<TicTacToe.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<TicTacToe.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<TicTacToeForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<TicTacToeShowTicTacToeService>();

        services.AddTransient<TicTacToeTask>();

        services.AddTransient<TicTacToeExecuteTicTacToeService>();

        #endregion

        return services;
    }
}
