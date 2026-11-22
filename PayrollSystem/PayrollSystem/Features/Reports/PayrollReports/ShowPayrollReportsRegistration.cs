using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.Reports.PayrollReports;

#region Related declarations

public static class ShowPayrollReportsRegistration
{
    public static IServiceCollection AddShowPayrollReportsFeature(this IServiceCollection services) => services.AddTransient<PayrollSystem.frm_reports>();
}

#endregion
