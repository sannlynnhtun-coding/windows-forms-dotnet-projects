using SchoolBusRouting.Features.Education.SchoolBusRouting;
using SchoolBusRouting.Shared.Database;

namespace SchoolBusRouting;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<SchoolBusRoutingDatabase>();

        #endregion

        #region SchoolBusRouting workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<SchoolBusRoutingForm>();
        services.AddTransient<HistoryReportForm>();
        services.AddTransient<SchoolBusRoutingShowSchoolBusRoutingService>();
        services.AddTransient<SchoolBusRoutingTask>();
        services.AddTransient<SchoolBusRoutingExecuteSchoolBusRoutingService>();

        #endregion

        return services;
    }
}
