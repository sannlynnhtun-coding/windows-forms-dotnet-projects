using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Reports.LibraryReports;

#region Related declarations

public static class GetBorrowedBooksReportRegistration
{
    public static IServiceCollection AddGetBorrowedBooksReportFeature(this IServiceCollection services) => services.AddTransient<LibraryReportsGetBorrowedBooksReportService>();
}

#endregion
