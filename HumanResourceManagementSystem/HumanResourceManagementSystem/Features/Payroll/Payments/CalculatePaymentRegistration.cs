using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Payroll.Payments;

#region Related declarations

public static class CalculatePaymentRegistration
{
    public static IServiceCollection AddCalculatePaymentFeature(this IServiceCollection services) => services.AddTransient<PaymentsCalculatePaymentService>();
}

#endregion
