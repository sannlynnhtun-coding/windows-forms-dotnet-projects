using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Circulation.OverdueSettlement;

#region Related declarations

public static class GetLoanOverdueDurationRegistration
{
    public static IServiceCollection AddGetLoanOverdueDurationFeature(this IServiceCollection services) => services.AddTransient<OverdueSettlementGetLoanOverdueDurationService>();
}

#endregion
