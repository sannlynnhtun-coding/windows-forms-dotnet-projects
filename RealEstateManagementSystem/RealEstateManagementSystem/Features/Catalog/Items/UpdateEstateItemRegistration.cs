using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Items;

#region Related declarations

public static class UpdateEstateItemRegistration
{
    public static IServiceCollection AddUpdateEstateItemFeature(this IServiceCollection services) => services.AddTransient<ItemsUpdateEstateItemService>();
}

#endregion
