using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.GetBorrowedBooksReport;

#region Related declarations

public static class GetBorrowedBooksReportRegistration
{
    public static IServiceCollection AddGetBorrowedBooksReportFeature(this IServiceCollection services) => services.AddTransient<GetBorrowedBooksReportService>();
}

#endregion
