using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Catalog.Items;

#region Related declarations

public static class GetItemsRegistration
{
    public static IServiceCollection AddGetItemsFeature(this IServiceCollection services) => services
        .AddTransient<InventorySystem.frmItems>()
        .AddTransient<ItemsGetItemsService>();
}

#endregion
