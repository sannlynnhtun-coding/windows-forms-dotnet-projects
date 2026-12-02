using BankingATMSimulation.Features.Enterprise.BankingATMSimulation;
using BankingATMSimulation.Shared.Database;

namespace BankingATMSimulation;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<BankingATMSimulationDatabase>();

        #endregion

        #region BankingATMSimulation workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<BankingATMSimulationForm>();
        services.AddTransient<HistoryReportForm>();
        services.AddTransient<BankingATMSimulationShowBankingATMSimulationService>();
        services.AddTransient<BankingATMSimulationTask>();
        services.AddTransient<BankingATMSimulationExecuteBankingATMSimulationService>();

        #endregion

        return services;
    }
}
