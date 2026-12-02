using LibraryManagementBook.Features.Education.LibraryManagementBook;
using LibraryManagementBook.Shared.Database;

namespace LibraryManagementBook;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<LibraryManagementBookDatabase>();

        #endregion

        #region LibraryManagementBook workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<LibraryManagementBookForm>();
        services.AddTransient<HistoryReportForm>();
        services.AddTransient<LibraryManagementBookShowLibraryManagementBookService>();
        services.AddTransient<LibraryManagementBookTask>();
        services.AddTransient<LibraryManagementBookExecuteLibraryManagementBookService>();

        #endregion

        return services;
    }
}
