using MP3MediaPlayer.Features.Utilities.MP3MediaPlayer;
using MP3MediaPlayer.Shared.Database;

namespace MP3MediaPlayer;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<MP3MediaPlayerDatabase>();

        #endregion

        #region MP3MediaPlayer workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<MP3MediaPlayer.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<MP3MediaPlayer.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<MP3MediaPlayerForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<MP3MediaPlayerShowMP3MediaPlayerService>();

        services.AddTransient<MP3MediaPlayerTask>();

        services.AddTransient<MP3MediaPlayerExecuteMP3MediaPlayerService>();

        #endregion

        return services;
    }
}
