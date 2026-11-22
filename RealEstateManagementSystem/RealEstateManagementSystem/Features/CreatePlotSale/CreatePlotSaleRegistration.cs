using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CreatePlotSale;

#region Related declarations

public static class CreatePlotSaleRegistration
{
    public static IServiceCollection AddCreatePlotSaleFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.PLOTSELL>()
        .AddTransient<CreatePlotSaleService>();
}

#endregion
