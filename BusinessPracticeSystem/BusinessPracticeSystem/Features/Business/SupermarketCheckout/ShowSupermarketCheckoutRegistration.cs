using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.SupermarketCheckout;

public static class ShowSupermarketCheckoutRegistration
{
    public static IServiceCollection AddShowSupermarketCheckoutFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<SupermarketCheckoutShowSupermarketCheckoutService>();

        return services;

        #endregion
    }
}
