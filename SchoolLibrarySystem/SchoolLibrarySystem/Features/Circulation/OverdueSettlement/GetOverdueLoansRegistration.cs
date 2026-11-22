using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Circulation.OverdueSettlement;

#region Related declarations

public static class GetOverdueLoansRegistration
{
    public static IServiceCollection AddGetOverdueLoansFeature(this IServiceCollection services) => services
        .AddTransient<SchoolLibrarySystem.frmOverdue>()
        .AddTransient<OverdueSettlementGetOverdueLoansService>();
}

#endregion
