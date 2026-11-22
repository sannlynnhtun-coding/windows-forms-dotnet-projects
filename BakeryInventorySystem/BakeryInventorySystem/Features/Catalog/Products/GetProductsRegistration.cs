using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Catalog.Products;

#region Related declarations

public static class GetProductsRegistration
{
    public static IServiceCollection AddGetProductsFeature(this IServiceCollection services) => services
        .AddTransient<BakeryInventorySystem.frmListofProducts>()
        .AddTransient<ProductsGetProductsService>();
}

#endregion
