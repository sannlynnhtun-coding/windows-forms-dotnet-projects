using MemoryCardMatching.Features.Games.MemoryCardMatching;
using MemoryCardMatching.Shared.Database;

namespace MemoryCardMatching;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<MemoryCardMatchingDatabase>();

        #endregion

        #region MemoryCardMatching workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<MemoryCardMatchingForm>();
        services.AddTransient<HistoryReportForm>();
        services.AddTransient<MemoryCardMatchingShowMemoryCardMatchingService>();
        services.AddTransient<MemoryCardMatchingTask>();
        services.AddTransient<MemoryCardMatchingExecuteMemoryCardMatchingService>();

        #endregion

        return services;
    }
}
