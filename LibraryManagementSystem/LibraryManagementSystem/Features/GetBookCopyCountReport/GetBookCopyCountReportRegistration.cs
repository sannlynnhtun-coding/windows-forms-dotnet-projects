using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.GetBookCopyCountReport;

#region Related declarations

public static class GetBookCopyCountReportRegistration
{
    public static IServiceCollection AddGetBookCopyCountReportFeature(this IServiceCollection services) => services.AddTransient<GetBookCopyCountReportService>();
}

#endregion
