using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Reports.PaymentReports;

#region Related declarations

public static class GetPaymentReportRegistration
{
    public static IServiceCollection AddGetPaymentReportFeature(this IServiceCollection services) => services
        .AddTransient<HumanResourceManagementSystem.Pay_RPT>()
        .AddTransient<PaymentReportsGetPaymentReportService>();
}

#endregion
