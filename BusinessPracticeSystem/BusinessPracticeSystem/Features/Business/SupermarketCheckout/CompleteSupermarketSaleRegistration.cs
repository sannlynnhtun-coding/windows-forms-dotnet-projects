using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.SupermarketCheckout;

public static class CompleteSupermarketSaleRegistration
{
    public static IServiceCollection AddCompleteSupermarketSaleFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<SupermarketCheckoutCompleteSupermarketSaleService>();

        return services;

        #endregion
    }
}
