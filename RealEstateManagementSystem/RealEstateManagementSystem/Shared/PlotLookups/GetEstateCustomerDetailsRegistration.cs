using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Shared.PlotLookups;

#region Related declarations

public static class GetEstateCustomerDetailsRegistration
{
    public static IServiceCollection AddGetEstateCustomerDetailsFeature(this IServiceCollection services) => services.AddTransient<PlotLookupsGetEstateCustomerDetailsService>();
}

#endregion
