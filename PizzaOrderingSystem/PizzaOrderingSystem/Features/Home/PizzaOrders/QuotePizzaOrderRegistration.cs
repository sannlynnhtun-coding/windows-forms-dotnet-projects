using Microsoft.Extensions.DependencyInjection;


namespace PizzaOrderingSystem.Features.Ordering.PizzaOrders;

#region Related declarations

public static class QuotePizzaOrderRegistration
{
    public static IServiceCollection AddQuotePizzaOrderFeature(this IServiceCollection services) => services.AddTransient<PizzaOrdersQuotePizzaOrderService>();
}

#endregion
