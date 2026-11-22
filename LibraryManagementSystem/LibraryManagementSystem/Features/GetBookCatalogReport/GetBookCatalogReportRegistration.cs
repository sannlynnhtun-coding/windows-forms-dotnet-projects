using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.GetBookCatalogReport;

#region Related declarations

public static class GetBookCatalogReportRegistration
{
    public static IServiceCollection AddGetBookCatalogReportFeature(this IServiceCollection services) => services.AddTransient<GetBookCatalogReportService>();
}

#endregion
