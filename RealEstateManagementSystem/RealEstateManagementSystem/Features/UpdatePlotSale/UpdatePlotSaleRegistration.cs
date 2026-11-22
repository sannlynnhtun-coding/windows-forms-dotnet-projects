using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.UpdatePlotSale;

#region Related declarations

public static class UpdatePlotSaleRegistration
{
    public static IServiceCollection AddUpdatePlotSaleFeature(this IServiceCollection services) => services.AddTransient<UpdatePlotSaleService>();
}

#endregion
