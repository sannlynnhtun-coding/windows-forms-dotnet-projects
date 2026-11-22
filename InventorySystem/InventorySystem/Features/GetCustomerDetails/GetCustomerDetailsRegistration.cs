using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetCustomerDetails;

#region Related declarations

public static class GetCustomerDetailsRegistration
{
    public static IServiceCollection AddGetCustomerDetailsFeature(this IServiceCollection services) => services.AddTransient<GetCustomerDetailsService>();
}

#endregion
