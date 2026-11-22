using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Administration.DatabaseBackup;

#region Related declarations

public static class BackupDatabaseRegistration
{
    public static IServiceCollection AddBackupDatabaseFeature(this IServiceCollection services) => services.AddTransient<DatabaseBackupBackupDatabaseService>();
}

#endregion
