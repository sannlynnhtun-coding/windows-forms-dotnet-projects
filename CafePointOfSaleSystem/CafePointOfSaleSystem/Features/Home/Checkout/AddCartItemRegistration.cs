using System;
using CafePointOfSaleSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.Sales.Checkout;

#region Related declarations

public static class AddCartItemRegistration
{
    public static IServiceCollection AddAddCartItemFeature(this IServiceCollection services) => services.AddTransient<Func<CafeCart, CheckoutAddCartItemService>>(
        _ => cart => new CheckoutAddCartItemService(
        cart));
}

#endregion
