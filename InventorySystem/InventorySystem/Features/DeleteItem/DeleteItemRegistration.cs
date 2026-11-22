using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.DeleteItem;

#region Related declarations

public static class DeleteItemRegistration
{
    public static IServiceCollection AddDeleteItemFeature(this IServiceCollection services) => services.AddTransient<DeleteItemService>();
}

#endregion
