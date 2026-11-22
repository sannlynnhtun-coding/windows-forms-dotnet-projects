using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.GetPayslipReport;

#region Related declarations

public static class GetPayslipReportRegistration
{
    public static IServiceCollection AddGetPayslipReportFeature(this IServiceCollection services) => services.AddTransient<GetPayslipReportService>();
}

#endregion
