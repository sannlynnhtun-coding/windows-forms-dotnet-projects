using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.GetOverdueBooksReport;

#region Related declarations

public static class GetOverdueBooksReportRegistration
{
    public static IServiceCollection AddGetOverdueBooksReportFeature(this IServiceCollection services) => services.AddTransient<GetOverdueBooksReportService>();
}

#endregion
