using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.Catalog.Products;

#region Related declarations

public static class CreateProductRegistration
{
    public static IServiceCollection AddCreateProductFeature(this IServiceCollection services) => services.AddTransient<ProductsCreateProductService>();
}

#endregion
