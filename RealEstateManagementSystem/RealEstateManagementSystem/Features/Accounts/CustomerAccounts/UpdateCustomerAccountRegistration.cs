using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Accounts.CustomerAccounts;

#region Related declarations

public static class UpdateCustomerAccountRegistration
{
    public static IServiceCollection AddUpdateCustomerAccountFeature(this IServiceCollection services) => services.AddTransient<CustomerAccountsUpdateCustomerAccountService>();
}

#endregion
