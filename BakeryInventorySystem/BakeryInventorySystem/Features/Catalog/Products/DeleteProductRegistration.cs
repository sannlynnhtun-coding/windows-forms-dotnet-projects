using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Catalog.Products;

#region Related declarations

public static class DeleteProductRegistration
{
    public static IServiceCollection AddDeleteProductFeature(this IServiceCollection services) => services.AddTransient<ProductsDeleteProductService>();
}

#endregion
