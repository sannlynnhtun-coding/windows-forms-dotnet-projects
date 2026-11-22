using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.GetBorrowedBooksReport;

#region Related declarations

public static class GetBorrowedBooksReportRegistration
{
    public static IServiceCollection AddGetBorrowedBooksReportFeature(this IServiceCollection services) => services.AddTransient<GetBorrowedBooksReportService>();
}

#endregion
