using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.UpdatePayment;

#region Related declarations

public static class UpdatePaymentRegistration
{
    public static IServiceCollection AddUpdatePaymentFeature(this IServiceCollection services) => services.AddTransient<UpdatePaymentService>();
}

#endregion
