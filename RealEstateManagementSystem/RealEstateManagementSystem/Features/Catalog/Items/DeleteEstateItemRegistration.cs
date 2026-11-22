using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Items;

#region Related declarations

public static class DeleteEstateItemRegistration
{
    public static IServiceCollection AddDeleteEstateItemFeature(this IServiceCollection services) => services.AddTransient<ItemsDeleteEstateItemService>();
}

#endregion
