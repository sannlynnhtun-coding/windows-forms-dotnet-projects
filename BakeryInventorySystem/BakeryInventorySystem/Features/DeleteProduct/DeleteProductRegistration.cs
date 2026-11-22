using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.DeleteProduct;

#region Related declarations

public static class DeleteProductRegistration
{
    public static IServiceCollection AddDeleteProductFeature(this IServiceCollection services) => services.AddTransient<DeleteProductService>();
}

#endregion
