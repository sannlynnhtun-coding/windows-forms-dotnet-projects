using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.BackupDatabase;

#region Related declarations

public static class BackupDatabaseRegistration
{
    public static IServiceCollection AddBackupDatabaseFeature(this IServiceCollection services) => services.AddTransient<BackupDatabaseService>();
}

#endregion
