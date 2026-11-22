using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Circulation.OverdueSettlement;

#region Related declarations

public static class GetOverdueLoansRegistration
{
    public static IServiceCollection AddGetOverdueLoansFeature(this IServiceCollection services) => services
        .AddTransient<LibraryManagementSystem.frmOverdue>()
        .AddTransient<OverdueSettlementGetOverdueLoansService>();
}

#endregion
