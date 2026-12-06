using PasswordManagerGenerator.Features.Utilities.PasswordManagerGenerator;
using PasswordManagerGenerator.Shared.Database;

namespace PasswordManagerGenerator;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<PasswordManagerGeneratorDatabase>();

        #endregion

        #region PasswordManagerGenerator workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<PasswordManagerGenerator.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<PasswordManagerGenerator.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<PasswordManagerGeneratorForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<PasswordManagerGeneratorShowPasswordManagerGeneratorService>();

        services.AddTransient<PasswordManagerGeneratorTask>();

        services.AddTransient<PasswordManagerGeneratorExecutePasswordManagerGeneratorService>();

        #endregion

        return services;
    }
}
