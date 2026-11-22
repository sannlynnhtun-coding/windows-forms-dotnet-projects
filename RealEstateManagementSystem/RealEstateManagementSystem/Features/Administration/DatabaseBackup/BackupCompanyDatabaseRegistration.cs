using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Administration.DatabaseBackup;

#region Related declarations

public static class BackupCompanyDatabaseRegistration
{
    public static IServiceCollection AddBackupCompanyDatabaseFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.frmBackup>()
        .AddTransient<DatabaseBackupBackupCompanyDatabaseService>();
}

#endregion
