using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.CreatePayment;

#region Related declarations

public static class CreatePaymentRegistration
{
    public static IServiceCollection AddCreatePaymentFeature(this IServiceCollection services) => services.AddTransient<CreatePaymentService>();
}

#endregion
