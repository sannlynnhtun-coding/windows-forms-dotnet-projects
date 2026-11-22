using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetItems;

#region Related declarations

public static class GetItemsRegistration
{
    public static IServiceCollection AddGetItemsFeature(this IServiceCollection services) => services
        .AddTransient<InventorySystem.frmItems>()
        .AddTransient<GetItemsService>();
}

#endregion
