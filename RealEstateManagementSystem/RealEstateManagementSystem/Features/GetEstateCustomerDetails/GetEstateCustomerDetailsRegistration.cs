using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetEstateCustomerDetails;

#region Related declarations

public static class GetEstateCustomerDetailsRegistration
{
    public static IServiceCollection AddGetEstateCustomerDetailsFeature(this IServiceCollection services) => services.AddTransient<GetEstateCustomerDetailsService>();
}

#endregion
