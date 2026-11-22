using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Sales.OpticalSales;

#region Related declarations

public static class ShowOPTICALSALEScreenRegistration
{
    public static IServiceCollection AddShowOPTICALSALEScreenFeature(this IServiceCollection services) => services.AddTransient<RealEstateManagementSystem.OPTICALSALE>();
}

#endregion
