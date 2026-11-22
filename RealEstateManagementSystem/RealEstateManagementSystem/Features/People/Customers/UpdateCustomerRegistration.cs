using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.People.Customers;

#region Related declarations

public static class UpdateCustomerRegistration
{
    public static IServiceCollection AddUpdateCustomerFeature(this IServiceCollection services) => services.AddTransient<CustomersUpdateCustomerService>();
}

#endregion
