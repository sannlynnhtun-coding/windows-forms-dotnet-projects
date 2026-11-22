using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Catalog.Items;

#region Related declarations

public static class GetItemDetailsRegistration
{
    public static IServiceCollection AddGetItemDetailsFeature(this IServiceCollection services) => services.AddTransient<ItemsGetItemDetailsService>();
}

#endregion
