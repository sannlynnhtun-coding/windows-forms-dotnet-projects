using System;
using CafePointOfSaleSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.Sales.Checkout;

#region Related declarations

public static class RemoveCartItemRegistration
{
    public static IServiceCollection AddRemoveCartItemFeature(this IServiceCollection services) => services.AddTransient<Func<CafeCart, CheckoutRemoveCartItemService>>(
        _ => cart => new CheckoutRemoveCartItemService(
        cart));
}

#endregion
