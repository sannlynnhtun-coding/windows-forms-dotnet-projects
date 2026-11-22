using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.UpdateCustomer;

#region Related declarations

public static class UpdateCustomerRegistration
{
    public static IServiceCollection AddUpdateCustomerFeature(this IServiceCollection services) => services.AddTransient<UpdateCustomerService>();
}

#endregion
