using HangmanWordGuessing.Features.Games.HangmanWordGuessing;
using HangmanWordGuessing.Shared.Database;

namespace HangmanWordGuessing;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<HangmanWordGuessingDatabase>();

        #endregion

        #region HangmanWordGuessing workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<HangmanWordGuessing.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<HangmanWordGuessing.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<HangmanWordGuessingForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<HangmanWordGuessingShowHangmanWordGuessingService>();

        services.AddTransient<HangmanWordGuessingTask>();

        services.AddTransient<HangmanWordGuessingExecuteHangmanWordGuessingService>();

        #endregion

        return services;
    }
}
