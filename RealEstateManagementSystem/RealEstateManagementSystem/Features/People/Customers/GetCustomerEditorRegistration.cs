using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.People.Customers;

#region Related declarations

public static class GetCustomerEditorRegistration
{
    public static IServiceCollection AddGetCustomerEditorFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.CUSTOMER>()
        .AddTransient<CustomersGetCustomerEditorService>();
}

#endregion
