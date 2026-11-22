using BusinessPracticeSystem.Shared.Presentation;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.SupermarketCheckout;

public static class SupermarketCheckoutScreenRegistration
{
    public static IServiceCollection AddSupermarketCheckoutScreen(this IServiceCollection services)
    {
        #region Register this workflow starting screen

        services.AddTransient<SupermarketCheckoutForm>();

        services.AddSingleton(
            new TitleScreenRoute(
            1,
            provider => provider.GetRequiredService<SupermarketCheckoutForm>()));

        return services;

        #endregion
    }
}
