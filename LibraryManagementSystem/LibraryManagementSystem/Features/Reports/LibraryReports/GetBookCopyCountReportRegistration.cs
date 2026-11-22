using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Reports.LibraryReports;

#region Related declarations

public static class GetBookCopyCountReportRegistration
{
    public static IServiceCollection AddGetBookCopyCountReportFeature(this IServiceCollection services) => services.AddTransient<LibraryReportsGetBookCopyCountReportService>();
}

#endregion
