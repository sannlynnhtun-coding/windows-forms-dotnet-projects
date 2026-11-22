using System;
using CafePointOfSaleSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.RemoveCartItem;

#region Related declarations

public static class RemoveCartItemRegistration
{
    public static IServiceCollection AddRemoveCartItemFeature(this IServiceCollection services) => services.AddTransient<Func<CafeCart, RemoveCartItemService>>(
        _ => cart => new RemoveCartItemService(
        cart));
}

#endregion
