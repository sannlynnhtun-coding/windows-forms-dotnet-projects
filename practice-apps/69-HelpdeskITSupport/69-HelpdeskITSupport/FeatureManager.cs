using HelpdeskITSupport.Features.Enterprise.HelpdeskITSupport;
using HelpdeskITSupport.Shared.Database;

namespace HelpdeskITSupport;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<HelpdeskITSupportDatabase>();

        #endregion

        #region HelpdeskITSupport workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<HelpdeskITSupport.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<HelpdeskITSupport.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<HelpdeskITSupportForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<HelpdeskITSupportShowHelpdeskITSupportService>();

        services.AddTransient<HelpdeskITSupportTask>();

        services.AddTransient<HelpdeskITSupportExecuteHelpdeskITSupportService>();

        #endregion

        return services;
    }
}
