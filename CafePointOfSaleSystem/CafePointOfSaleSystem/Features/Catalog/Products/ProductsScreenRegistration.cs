using Microsoft.Extensions.DependencyInjection;

namespace CafePointOfSaleSystem.Features.Catalog.Products;

#region Related declarations

public static class ProductsScreenRegistration
{
    public static IServiceCollection AddProductsScreen(this IServiceCollection services) => services.AddTransient<CafePointOfSaleSystem.ViewProductsForm>();
}

#endregion
