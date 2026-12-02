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
        services.AddTransient<DashboardForm>();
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
