using CafeBilling.Features.Business.CafeBilling;
using CafeBilling.Shared.Database;

namespace CafeBilling;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<CafeBillingDatabase>();

        #endregion

        #region CafeBilling workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<CafeBillingForm>();
        services.AddTransient<DayCloseForm>();
        services.AddTransient<CafeBillingShowCafeBillingService>();
        services.AddTransient<CafeBillingTask>();
        services.AddTransient<CafeBillingExecuteCafeBillingService>();

        #endregion

        return services;
    }
}
