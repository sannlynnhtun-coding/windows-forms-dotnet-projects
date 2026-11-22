using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.Payroll.PayrollProcessing;

#region Related declarations

public static class GetPayrollHistoryRegistration
{
    public static IServiceCollection AddGetPayrollHistoryFeature(this IServiceCollection services) => services
        .AddTransient<PayrollSystem.frm_Payroll>()
        .AddTransient<PayrollProcessingGetPayrollHistoryService>();
}

#endregion
