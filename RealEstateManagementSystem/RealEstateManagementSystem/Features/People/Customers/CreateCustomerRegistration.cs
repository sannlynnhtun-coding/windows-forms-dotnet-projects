using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.People.Customers;

#region Related declarations

public static class CreateCustomerRegistration
{
    public static IServiceCollection AddCreateCustomerFeature(this IServiceCollection services) => services.AddTransient<CustomersCreateCustomerService>();
}

#endregion
