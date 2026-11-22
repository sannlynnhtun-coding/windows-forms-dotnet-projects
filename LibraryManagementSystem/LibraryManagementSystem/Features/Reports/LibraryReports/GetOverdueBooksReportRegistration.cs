using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Reports.LibraryReports;

#region Related declarations

public static class GetOverdueBooksReportRegistration
{
    public static IServiceCollection AddGetOverdueBooksReportFeature(this IServiceCollection services) => services.AddTransient<LibraryReportsGetOverdueBooksReportService>();
}

#endregion
