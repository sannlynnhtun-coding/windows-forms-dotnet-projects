using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetAccountLedger;

#region Related declarations

public static class GetAccountLedgerRegistration
{
    public static IServiceCollection AddGetAccountLedgerFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.LEDGERAM>()
        .AddTransient<GetAccountLedgerService>();
}

#endregion
