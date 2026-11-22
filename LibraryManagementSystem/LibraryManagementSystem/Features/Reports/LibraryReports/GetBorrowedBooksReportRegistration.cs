using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Reports.LibraryReports;

#region Related declarations

public static class GetBorrowedBooksReportRegistration
{
    public static IServiceCollection AddGetBorrowedBooksReportFeature(this IServiceCollection services) => services.AddTransient<LibraryReportsGetBorrowedBooksReportService>();
}

#endregion
