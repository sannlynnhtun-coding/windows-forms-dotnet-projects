using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetUnpaidPlotInstallments;

#region Related declarations

public static class GetUnpaidPlotInstallmentsRegistration
{
    public static IServiceCollection AddGetUnpaidPlotInstallmentsFeature(this IServiceCollection services) => services.AddTransient<GetUnpaidPlotInstallmentsService>();
}

#endregion
