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

        services.AddTransient<BloodBankDonorForm>();
        services.AddTransient<BloodBankDonorShowBloodBankDonorService>();
        services.AddTransient<BloodBankDonorTask>();
        services.AddTransient<BloodBankDonorExecuteBloodBankDonorService>();

        #endregion

        return services;
    }
}
