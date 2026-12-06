using ScientificProgrammerCalculator.Features.Utilities.ScientificProgrammerCalculator;
using ScientificProgrammerCalculator.Shared.Database;

namespace ScientificProgrammerCalculator;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<ScientificProgrammerCalculatorDatabase>();

        #endregion

        #region ScientificProgrammerCalculator workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<ScientificProgrammerCalculator.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<ScientificProgrammerCalculator.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<ScientificProgrammerCalculatorForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<ScientificProgrammerCalculatorShowScientificProgrammerCalculatorService>();

        services.AddTransient<ScientificProgrammerCalculatorTask>();

        services.AddTransient<ScientificProgrammerCalculatorExecuteScientificProgrammerCalculatorService>();

        #endregion

        return services;
    }
}
