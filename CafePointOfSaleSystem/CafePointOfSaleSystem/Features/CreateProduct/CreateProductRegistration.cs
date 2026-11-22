using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.CreateProduct;

#region Related declarations

public static class CreateProductRegistration
{
    public static IServiceCollection AddCreateProductFeature(this IServiceCollection services) => services.AddTransient<CreateProductService>();
}

#endregion
