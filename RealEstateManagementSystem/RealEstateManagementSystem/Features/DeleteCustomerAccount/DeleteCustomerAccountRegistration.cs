using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.DeleteCustomerAccount;

#region Related declarations

public static class DeleteCustomerAccountRegistration
{
    public static IServiceCollection AddDeleteCustomerAccountFeature(this IServiceCollection services) => services.AddTransient<DeleteCustomerAccountService>();
}

#endregion
