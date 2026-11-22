using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.AddPlotInstallment;

#region Related declarations

public static class AddPlotInstallmentRegistration
{
    public static IServiceCollection AddAddPlotInstallmentFeature(this IServiceCollection services) => services.AddTransient<AddPlotInstallmentService>();
}

#endregion
