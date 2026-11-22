using Microsoft.Extensions.DependencyInjection;


namespace PizzaOrderingSystem.Features.TakePizzaPayment;

#region Related declarations

public static class TakePizzaPaymentRegistration
{
    public static IServiceCollection AddTakePizzaPaymentFeature(this IServiceCollection services) => services.AddTransient<TakePizzaPaymentService>();
}

#endregion
