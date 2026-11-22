using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Shared.PlotLookups;

#region Related declarations

public static class GetEstateCustomersRegistration
{
    public static IServiceCollection AddGetEstateCustomersFeature(this IServiceCollection services) => services.AddTransient<PlotLookupsGetEstateCustomersService>();
}

#endregion
