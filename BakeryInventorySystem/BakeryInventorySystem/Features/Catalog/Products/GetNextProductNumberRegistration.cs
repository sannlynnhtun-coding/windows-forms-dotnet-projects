using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Catalog.Products;

#region Related declarations

public static class GetNextProductNumberRegistration
{
    public static IServiceCollection AddGetNextProductNumberFeature(this IServiceCollection services) => services.AddTransient<ProductsGetNextProductNumberService>();
}

#endregion
