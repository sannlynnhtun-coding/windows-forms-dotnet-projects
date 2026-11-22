using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.UpdateItem;

#region Related declarations

public static class UpdateItemRegistration
{
    public static IServiceCollection AddUpdateItemFeature(this IServiceCollection services) => services.AddTransient<UpdateItemService>();
}

#endregion
