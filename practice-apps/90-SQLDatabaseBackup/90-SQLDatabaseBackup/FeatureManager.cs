using SQLDatabaseBackup.Features.Utilities.SQLDatabaseBackup;
using SQLDatabaseBackup.Shared.Database;

namespace SQLDatabaseBackup;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<SQLDatabaseBackupDatabase>();

        #endregion

        #region SQLDatabaseBackup workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<SQLDatabaseBackup.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<SQLDatabaseBackup.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<SQLDatabaseBackupForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<SQLDatabaseBackupShowSQLDatabaseBackupService>();

        services.AddTransient<SQLDatabaseBackupTask>();

        services.AddTransient<SQLDatabaseBackupExecuteSQLDatabaseBackupService>();

        #endregion

        return services;
    }
}
