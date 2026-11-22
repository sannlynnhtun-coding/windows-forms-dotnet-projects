using System;
using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.UpdateProduct;

#region Related declarations

public static class UpdateProductRegistration
{
    public static IServiceCollection AddUpdateProductFeature(this IServiceCollection services) => services
        .AddTransient<Func<string, BakeryInventorySystem.frmListofProducts, BakeryInventorySystem.frmEditProduct>>(
            sp => (
            code,
            parent) => new(
                code,
                parent,
                sp))
        .AddTransient<UpdateProductService>();
}

#endregion
