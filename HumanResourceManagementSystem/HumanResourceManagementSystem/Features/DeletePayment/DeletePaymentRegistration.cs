using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.DeletePayment;

#region Related declarations

public static class DeletePaymentRegistration
{
    public static IServiceCollection AddDeletePaymentFeature(this IServiceCollection services) => services.AddTransient<DeletePaymentService>();
}

#endregion
