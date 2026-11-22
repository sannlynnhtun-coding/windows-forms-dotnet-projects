using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetEstateCustomers;

#region Related declarations

public static class GetEstateCustomersRegistration
{
    public static IServiceCollection AddGetEstateCustomersFeature(this IServiceCollection services) => services.AddTransient<GetEstateCustomersService>();
}

#endregion
