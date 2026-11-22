using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Circulation.OverdueSettlement;

#region Related declarations

public static class CalculateOverdueFeeRegistration
{
    public static IServiceCollection AddCalculateOverdueFeeFeature(this IServiceCollection services) => services.AddTransient<OverdueSettlementCalculateOverdueFeeService>();
}

#endregion
