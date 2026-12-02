using HardwareBilling.Features.Business.HardwareBilling;
using HardwareBilling.Shared.Database;

namespace HardwareBilling;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<HardwareDatabase>();

        #endregion

        #region Hardware billing workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<HardwareBillingForm>();
        services.AddTransient<PurchaseEntryForm>();
        services.AddTransient<HardwareBillingShowHardwareBillingService>();
        services.AddTransient<HardwareBillingSaleTask>();
        services.AddTransient<HardwareBillingCompleteHardwareSaleService>();

        #endregion

        return services;
    }
}
