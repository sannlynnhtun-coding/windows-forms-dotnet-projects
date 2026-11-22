using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetNextPlotReceiptNumber;

#region Related declarations

public static class GetNextPlotReceiptNumberRegistration
{
    public static IServiceCollection AddGetNextPlotReceiptNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextPlotReceiptNumberService>();
}

#endregion
