using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetPlotInstallmentBalance;

#region Related declarations

public static class GetPlotInstallmentBalanceRegistration
{
    public static IServiceCollection AddGetPlotInstallmentBalanceFeature(this IServiceCollection services) => services.AddTransient<GetPlotInstallmentBalanceService>();
}

#endregion
