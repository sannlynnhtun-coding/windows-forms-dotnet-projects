using ClipboardHistoryManager.Features.Utilities.ClipboardHistoryManager;
using ClipboardHistoryManager.Shared.Database;

namespace ClipboardHistoryManager;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<ClipboardHistoryManagerDatabase>();

        #endregion

        #region ClipboardHistoryManager workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<ClipboardHistoryManager.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<ClipboardHistoryManager.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<ClipboardHistoryManagerForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<ClipboardHistoryManagerShowClipboardHistoryManagerService>();

        services.AddTransient<ClipboardHistoryManagerTask>();

        services.AddTransient<ClipboardHistoryManagerExecuteClipboardHistoryManagerService>();

        #endregion

        return services;
    }
}
