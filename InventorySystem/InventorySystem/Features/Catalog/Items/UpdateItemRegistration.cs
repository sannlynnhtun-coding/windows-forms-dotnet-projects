using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Catalog.Items;

#region Related declarations

public static class UpdateItemRegistration
{
    public static IServiceCollection AddUpdateItemFeature(this IServiceCollection services) => services.AddTransient<ItemsUpdateItemService>();
}

#endregion
