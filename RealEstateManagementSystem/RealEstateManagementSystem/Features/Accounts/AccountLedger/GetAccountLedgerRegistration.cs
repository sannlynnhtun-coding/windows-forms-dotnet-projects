using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Accounts.AccountLedger;

#region Related declarations

public static class GetAccountLedgerRegistration
{
    public static IServiceCollection AddGetAccountLedgerFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.LEDGERAM>()
        .AddTransient<AccountLedgerGetAccountLedgerService>();
}

#endregion
