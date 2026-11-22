using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.GetCategories;

#region Related declarations

public static class GetCategoriesRegistration
{
    public static IServiceCollection AddGetCategoriesFeature(this IServiceCollection services) => services.AddTransient<GetCategoriesService>();
}

#endregion
