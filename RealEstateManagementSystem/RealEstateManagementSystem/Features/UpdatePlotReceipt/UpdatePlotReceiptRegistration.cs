using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.UpdatePlotReceipt;

#region Related declarations

public static class UpdatePlotReceiptRegistration
{
    public static IServiceCollection AddUpdatePlotReceiptFeature(this IServiceCollection services) => services.AddTransient<UpdatePlotReceiptService>();
}

#endregion
