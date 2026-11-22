using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetPlotSales;

#region Related declarations

public static class GetPlotSalesRegistration
{
    public static IServiceCollection AddGetPlotSalesFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.PLOTSELLDETAIL>()
        .AddTransient<GetPlotSalesService>();
}

#endregion
