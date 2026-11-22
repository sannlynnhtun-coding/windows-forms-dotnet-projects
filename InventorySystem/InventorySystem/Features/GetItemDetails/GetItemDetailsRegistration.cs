using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetItemDetails;

#region Related declarations

public static class GetItemDetailsRegistration
{
    public static IServiceCollection AddGetItemDetailsFeature(this IServiceCollection services) => services.AddTransient<GetItemDetailsService>();
}

#endregion
