using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Shared.AccountLookups;

#region Related declarations

public static class GetEstateAccountDetailsRegistration
{
    public static IServiceCollection AddGetEstateAccountDetailsFeature(this IServiceCollection services) => services.AddTransient<AccountLookupsGetEstateAccountDetailsService>();
}

#endregion
