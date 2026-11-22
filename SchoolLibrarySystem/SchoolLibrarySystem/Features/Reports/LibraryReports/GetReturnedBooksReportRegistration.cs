using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Reports.LibraryReports;

#region Related declarations

public static class GetReturnedBooksReportRegistration
{
    public static IServiceCollection AddGetReturnedBooksReportFeature(this IServiceCollection services) => services.AddTransient<LibraryReportsGetReturnedBooksReportService>();
}

#endregion
