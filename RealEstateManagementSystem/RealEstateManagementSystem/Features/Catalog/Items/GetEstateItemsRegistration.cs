using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Items;

#region Related declarations

public static class GetEstateItemsRegistration
{
    public static IServiceCollection AddGetEstateItemsFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.PRODUCTCREATION>()
        .AddTransient<ItemsGetEstateItemsService>();
}

#endregion
