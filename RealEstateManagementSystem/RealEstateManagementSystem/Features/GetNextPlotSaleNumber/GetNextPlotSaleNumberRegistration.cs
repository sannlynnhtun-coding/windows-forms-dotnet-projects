using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetNextPlotSaleNumber;

#region Related declarations

public static class GetNextPlotSaleNumberRegistration
{
    public static IServiceCollection AddGetNextPlotSaleNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextPlotSaleNumberService>();
}

#endregion
