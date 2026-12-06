using BloodBankDonor.Features.Healthcare.BloodBankDonor;
using BloodBankDonor.Shared.Database;

namespace BloodBankDonor;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<BloodBankDonorDatabase>();

        #endregion

        #region BloodBankDonor workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<BloodBankDonor.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<BloodBankDonor.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<BloodBankDonorForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<BloodBankDonorShowBloodBankDonorService>();

        services.AddTransient<BloodBankDonorTask>();

        services.AddTransient<BloodBankDonorExecuteBloodBankDonorService>();

        #endregion

        return services;
    }
}
