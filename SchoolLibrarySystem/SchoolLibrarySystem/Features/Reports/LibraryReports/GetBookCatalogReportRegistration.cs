using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Reports.LibraryReports;

#region Related declarations

public static class GetBookCatalogReportRegistration
{
    public static IServiceCollection AddGetBookCatalogReportFeature(this IServiceCollection services) => services.AddTransient<LibraryReportsGetBookCatalogReportService>();
}

#endregion
