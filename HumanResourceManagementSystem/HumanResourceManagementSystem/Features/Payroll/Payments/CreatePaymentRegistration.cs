using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Payroll.Payments;

#region Related declarations

public static class CreatePaymentRegistration
{
    public static IServiceCollection AddCreatePaymentFeature(this IServiceCollection services) => services.AddTransient<PaymentsCreatePaymentService>();
}

#endregion
