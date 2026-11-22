using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.CalculatePayment;

#region Related declarations

public static class CalculatePaymentRegistration
{
    public static IServiceCollection AddCalculatePaymentFeature(this IServiceCollection services) => services.AddTransient<CalculatePaymentService>();
}

#endregion
