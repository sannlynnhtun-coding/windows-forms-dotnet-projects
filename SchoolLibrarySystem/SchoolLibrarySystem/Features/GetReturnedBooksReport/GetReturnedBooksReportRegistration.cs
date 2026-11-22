using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.GetReturnedBooksReport;

#region Related declarations

public static class GetReturnedBooksReportRegistration
{
    public static IServiceCollection AddGetReturnedBooksReportFeature(this IServiceCollection services) => services.AddTransient<GetReturnedBooksReportService>();
}

#endregion
