using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.HardwareBilling;

public static class CompleteHardwareSaleRegistration
{
    public static IServiceCollection AddCompleteHardwareSaleFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<HardwareBillingCompleteHardwareSaleService>();

        return services;

        #endregion
    }
}
