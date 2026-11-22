using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Payroll.Payments;

#region Related declarations

public static class DeletePaymentRegistration
{
    public static IServiceCollection AddDeletePaymentFeature(this IServiceCollection services) => services.AddTransient<PaymentsDeletePaymentService>();
}

#endregion
