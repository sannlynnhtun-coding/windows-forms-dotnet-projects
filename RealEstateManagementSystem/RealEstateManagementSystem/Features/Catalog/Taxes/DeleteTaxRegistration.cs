using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Taxes;

#region Related declarations

public static class DeleteTaxRegistration
{
    public static IServiceCollection AddDeleteTaxFeature(this IServiceCollection services) => services.AddTransient<TaxesDeleteTaxService>();
}

#endregion
