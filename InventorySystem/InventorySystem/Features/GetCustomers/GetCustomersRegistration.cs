using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetCustomers;

#region Related declarations

public static class GetCustomersRegistration
{
    public static IServiceCollection AddGetCustomersFeature(this IServiceCollection services) => services.AddTransient<GetCustomersService>();
}

#endregion
