using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Accounts.CustomerAccounts;

#region Related declarations

public static class GetCustomerAccountEditorRegistration
{
    public static IServiceCollection AddGetCustomerAccountEditorFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.CUSTOMERENTRY>()
        .AddTransient<CustomerAccountsGetCustomerAccountEditorService>();
}

#endregion
