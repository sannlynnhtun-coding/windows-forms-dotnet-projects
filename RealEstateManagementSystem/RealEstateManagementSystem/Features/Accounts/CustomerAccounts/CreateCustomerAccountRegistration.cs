using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Accounts.CustomerAccounts;

#region Related declarations

public static class CreateCustomerAccountRegistration
{
    public static IServiceCollection AddCreateCustomerAccountFeature(this IServiceCollection services) => services.AddTransient<CustomerAccountsCreateCustomerAccountService>();
}

#endregion
