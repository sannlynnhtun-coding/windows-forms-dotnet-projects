using System;
using CafePointOfSaleSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.AddCartItem;

#region Related declarations

public static class AddCartItemRegistration
{
    public static IServiceCollection AddAddCartItemFeature(this IServiceCollection services) => services.AddTransient<Func<CafeCart, AddCartItemService>>(
        _ => cart => new AddCartItemService(
        cart));
}

#endregion
