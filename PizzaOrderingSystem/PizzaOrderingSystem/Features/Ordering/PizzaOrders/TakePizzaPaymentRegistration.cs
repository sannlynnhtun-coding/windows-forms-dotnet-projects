using Microsoft.Extensions.DependencyInjection;


namespace PizzaOrderingSystem.Features.Ordering.PizzaOrders;

#region Related declarations

public static class TakePizzaPaymentRegistration
{
    public static IServiceCollection AddTakePizzaPaymentFeature(this IServiceCollection services) => services.AddTransient<PizzaOrdersTakePizzaPaymentService>();
}

#endregion
