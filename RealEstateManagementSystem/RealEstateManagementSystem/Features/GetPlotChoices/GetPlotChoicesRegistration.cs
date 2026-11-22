using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetPlotChoices;

#region Related declarations

public static class GetPlotChoicesRegistration
{
    public static IServiceCollection AddGetPlotChoicesFeature(this IServiceCollection services) => services.AddTransient<GetPlotChoicesService>();
}

#endregion
