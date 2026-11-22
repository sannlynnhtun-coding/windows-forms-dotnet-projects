using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.BackupCompanyDatabase;

#region Related declarations

public static class BackupCompanyDatabaseRegistration
{
    public static IServiceCollection AddBackupCompanyDatabaseFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.frmBackup>()
        .AddTransient<BackupCompanyDatabaseService>();
}

#endregion
