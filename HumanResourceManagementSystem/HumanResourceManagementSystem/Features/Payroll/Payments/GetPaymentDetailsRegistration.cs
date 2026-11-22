using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Payroll.Payments;

#region Related declarations

public static class GetPaymentDetailsRegistration
{
    public static IServiceCollection AddGetPaymentDetailsFeature(this IServiceCollection services) => services.AddTransient<PaymentsGetPaymentDetailsService>();
}

#endregion
