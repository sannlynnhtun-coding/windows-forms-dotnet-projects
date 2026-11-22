using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CalculatePlotSale;

#region Related declarations

public static class CalculatePlotSaleRegistration
{
    public static IServiceCollection AddCalculatePlotSaleFeature(this IServiceCollection services) => services.AddTransient<CalculatePlotSaleService>();
}

#endregion
