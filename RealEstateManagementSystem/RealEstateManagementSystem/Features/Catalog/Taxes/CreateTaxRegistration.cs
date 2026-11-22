using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Taxes;

#region Related declarations

public static class CreateTaxRegistration
{
    public static IServiceCollection AddCreateTaxFeature(this IServiceCollection services) => services.AddTransient<TaxesCreateTaxService>();
}

#endregion
