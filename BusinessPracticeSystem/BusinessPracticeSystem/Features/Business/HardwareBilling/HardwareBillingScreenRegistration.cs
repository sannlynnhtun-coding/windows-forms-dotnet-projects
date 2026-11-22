using BusinessPracticeSystem.Shared.Presentation;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.HardwareBilling;

public static class HardwareBillingScreenRegistration
{
    public static IServiceCollection AddHardwareBillingScreen(this IServiceCollection services)
    {
        #region Register this workflow starting screen

        services.AddTransient<HardwareBillingForm>();

        services.AddSingleton(
            new TitleScreenRoute(
            10,
            provider => provider.GetRequiredService<HardwareBillingForm>()));

        return services;

        #endregion
    }
}
