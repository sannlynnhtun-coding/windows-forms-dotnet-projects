using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Reports.LibraryReports;

#region Related declarations

public static class GetBookCatalogReportRegistration
{
    public static IServiceCollection AddGetBookCatalogReportFeature(this IServiceCollection services) => services.AddTransient<LibraryReportsGetBookCatalogReportService>();
}

#endregion
