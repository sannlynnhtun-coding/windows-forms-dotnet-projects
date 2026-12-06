using LocalFileEncryption.Features.Utilities.LocalFileEncryption;
using LocalFileEncryption.Shared.Database;

namespace LocalFileEncryption;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<LocalFileEncryptionDatabase>();

        #endregion

        #region LocalFileEncryption workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<LocalFileEncryption.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<LocalFileEncryption.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<LocalFileEncryptionForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<LocalFileEncryptionShowLocalFileEncryptionService>();

        services.AddTransient<LocalFileEncryptionTask>();

        services.AddTransient<LocalFileEncryptionExecuteLocalFileEncryptionService>();

        #endregion

        return services;
    }
}
