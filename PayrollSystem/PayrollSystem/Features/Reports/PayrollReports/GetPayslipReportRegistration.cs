using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.Reports.PayrollReports;

#region Related declarations

public static class GetPayslipReportRegistration
{
    public static IServiceCollection AddGetPayslipReportFeature(this IServiceCollection services) => services.AddTransient<PayrollReportsGetPayslipReportService>();
}

#endregion
