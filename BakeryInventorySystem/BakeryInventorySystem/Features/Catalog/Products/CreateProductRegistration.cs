using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Catalog.Products;

#region Related declarations

public static class CreateProductRegistration
{
    public static IServiceCollection AddCreateProductFeature(this IServiceCollection services) => services
        .AddTransient<BakeryInventorySystem.frmProduct>()
        .AddTransient<ProductsCreateProductService>();
}

#endregion
