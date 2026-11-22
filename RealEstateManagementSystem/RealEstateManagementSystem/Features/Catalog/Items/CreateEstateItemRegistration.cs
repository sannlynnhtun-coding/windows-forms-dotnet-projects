using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Items;

#region Related declarations

public static class CreateEstateItemRegistration
{
    public static IServiceCollection AddCreateEstateItemFeature(this IServiceCollection services) => services.AddTransient<ItemsCreateEstateItemService>();
}

#endregion
