using LoanEMICalculator.Features.Enterprise.LoanEMICalculator;
using LoanEMICalculator.Shared.Database;

namespace LoanEMICalculator;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<LoanEMICalculatorDatabase>();

        #endregion

        #region LoanEMICalculator workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<LoanEMICalculator.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<LoanEMICalculator.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<LoanEMICalculatorForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<LoanEMICalculatorShowLoanEMICalculatorService>();

        services.AddTransient<LoanEMICalculatorTask>();

        services.AddTransient<LoanEMICalculatorExecuteLoanEMICalculatorService>();

        #endregion

        return services;
    }
}
