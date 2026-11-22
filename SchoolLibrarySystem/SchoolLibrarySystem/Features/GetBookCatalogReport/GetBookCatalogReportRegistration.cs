using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.GetBookCatalogReport;

#region Related declarations

public static class GetBookCatalogReportRegistration
{
    public static IServiceCollection AddGetBookCatalogReportFeature(this IServiceCollection services) => services.AddTransient<GetBookCatalogReportService>();
}

#endregion
