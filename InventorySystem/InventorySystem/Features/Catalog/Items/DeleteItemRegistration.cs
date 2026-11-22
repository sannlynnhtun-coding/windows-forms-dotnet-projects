using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Catalog.Items;

#region Related declarations

public static class DeleteItemRegistration
{
    public static IServiceCollection AddDeleteItemFeature(this IServiceCollection services) => services.AddTransient<ItemsDeleteItemService>();
}

#endregion
