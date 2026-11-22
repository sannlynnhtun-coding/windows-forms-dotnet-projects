using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.ShowEstateReportPreview;

#region Related declarations

public static class ShowEstateReportPreviewRegistration
{
    public static IServiceCollection AddShowEstateReportPreviewFeature(this IServiceCollection services) => services.AddTransient<RealEstateManagementSystem.frmReport>();
}

#endregion
