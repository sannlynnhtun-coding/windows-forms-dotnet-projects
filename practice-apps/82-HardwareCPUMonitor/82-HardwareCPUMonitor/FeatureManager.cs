using HardwareCPUMonitor.Features.Utilities.HardwareCPUMonitor;
using HardwareCPUMonitor.Shared.Database;

namespace HardwareCPUMonitor;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<HardwareCPUMonitorDatabase>();

        #endregion

        #region HardwareCPUMonitor workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<HardwareCPUMonitor.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<HardwareCPUMonitor.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<HardwareCPUMonitorForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<HardwareCPUMonitorShowHardwareCPUMonitorService>();

        services.AddTransient<HardwareCPUMonitorTask>();

        services.AddTransient<HardwareCPUMonitorExecuteHardwareCPUMonitorService>();

        #endregion

        return services;
    }
}
