using InpatientWardBed.Features.Healthcare.InpatientWardBed;
using InpatientWardBed.Shared.Database;

namespace InpatientWardBed;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<InpatientWardBedDatabase>();

        #endregion

        #region InpatientWardBed workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<InpatientWardBedForm>();
        services.AddTransient<HistoryReportForm>();
        services.AddTransient<InpatientWardBedShowInpatientWardBedService>();
        services.AddTransient<InpatientWardBedTask>();
        services.AddTransient<InpatientWardBedExecuteInpatientWardBedService>();

        #endregion

        return services;
    }
}
