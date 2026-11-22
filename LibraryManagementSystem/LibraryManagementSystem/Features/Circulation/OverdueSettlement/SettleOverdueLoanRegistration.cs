using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Circulation.OverdueSettlement;

#region Related declarations

public static class SettleOverdueLoanRegistration
{
    public static IServiceCollection AddSettleOverdueLoanFeature(this IServiceCollection services) => services.AddTransient<OverdueSettlementSettleOverdueLoanService>();
}

#endregion
