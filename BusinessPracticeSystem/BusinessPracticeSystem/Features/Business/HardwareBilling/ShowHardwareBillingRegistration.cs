using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.HardwareBilling;

public static class ShowHardwareBillingRegistration
{
    public static IServiceCollection AddShowHardwareBillingFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<HardwareBillingShowHardwareBillingService>();

        return services;

        #endregion
    }
}
