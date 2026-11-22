using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.CreateProduct;

#region Related declarations

public static class CreateProductRegistration
{
    public static IServiceCollection AddCreateProductFeature(this IServiceCollection services) => services
        .AddTransient<BakeryInventorySystem.frmProduct>()
        .AddTransient<CreateProductService>();
}

#endregion
