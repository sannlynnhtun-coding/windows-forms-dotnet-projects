using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Payroll.Payments;

#region Related declarations

public static class UpdatePaymentRegistration
{
    public static IServiceCollection AddUpdatePaymentFeature(this IServiceCollection services) => services.AddTransient<PaymentsUpdatePaymentService>();
}

#endregion
