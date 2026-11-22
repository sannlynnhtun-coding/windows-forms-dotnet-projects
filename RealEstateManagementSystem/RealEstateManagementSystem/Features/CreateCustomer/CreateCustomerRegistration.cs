using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CreateCustomer;

#region Related declarations

public static class CreateCustomerRegistration
{
    public static IServiceCollection AddCreateCustomerFeature(this IServiceCollection services) => services.AddTransient<CreateCustomerService>();
}

#endregion
