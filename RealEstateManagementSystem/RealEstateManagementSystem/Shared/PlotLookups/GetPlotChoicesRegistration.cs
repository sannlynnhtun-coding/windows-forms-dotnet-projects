using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Shared.PlotLookups;

#region Related declarations

public static class GetPlotChoicesRegistration
{
    public static IServiceCollection AddGetPlotChoicesFeature(this IServiceCollection services) => services.AddTransient<PlotLookupsGetPlotChoicesService>();
}

#endregion
