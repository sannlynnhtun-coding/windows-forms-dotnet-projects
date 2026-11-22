using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.GetProducts;

#region Related declarations

public static class GetProductsRegistration
{
    public static IServiceCollection AddGetProductsFeature(this IServiceCollection services) => services
        .AddTransient<CafePointOfSaleSystem.ViewProductsForm>()
        .AddTransient<GetProductsService>();
}

#endregion
