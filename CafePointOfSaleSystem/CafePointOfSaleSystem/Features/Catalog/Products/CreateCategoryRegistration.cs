using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.Catalog.Products;

#region Related declarations

public static class CreateCategoryRegistration
{
    public static IServiceCollection AddCreateCategoryFeature(this IServiceCollection services) => services.AddTransient<ProductsCreateCategoryService>();
}

#endregion
