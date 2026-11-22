using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetPlotInstallments;

#region Related declarations

public static class GetPlotInstallmentsRegistration
{
    public static IServiceCollection AddGetPlotInstallmentsFeature(this IServiceCollection services) => services.AddTransient<GetPlotInstallmentsService>();
}

#endregion
