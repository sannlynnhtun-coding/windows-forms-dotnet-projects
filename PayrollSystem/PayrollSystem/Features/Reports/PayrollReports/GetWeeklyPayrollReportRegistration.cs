using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.Reports.PayrollReports;

#region Related declarations

public static class GetWeeklyPayrollReportRegistration
{
    public static IServiceCollection AddGetWeeklyPayrollReportFeature(this IServiceCollection services) => services.AddTransient<PayrollReportsGetWeeklyPayrollReportService>();
}

#endregion
