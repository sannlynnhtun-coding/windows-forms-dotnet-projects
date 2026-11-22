using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Reports.LibraryReports;

#region Related declarations

public static class GetOverdueBooksReportRegistration
{
    public static IServiceCollection AddGetOverdueBooksReportFeature(this IServiceCollection services) => services.AddTransient<LibraryReportsGetOverdueBooksReportService>();
}

#endregion
