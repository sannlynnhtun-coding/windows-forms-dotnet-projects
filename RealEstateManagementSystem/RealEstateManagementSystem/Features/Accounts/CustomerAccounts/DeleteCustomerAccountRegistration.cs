using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Accounts.CustomerAccounts;

#region Related declarations

public static class DeleteCustomerAccountRegistration
{
    public static IServiceCollection AddDeleteCustomerAccountFeature(this IServiceCollection services) => services.AddTransient<CustomerAccountsDeleteCustomerAccountService>();
}

#endregion
