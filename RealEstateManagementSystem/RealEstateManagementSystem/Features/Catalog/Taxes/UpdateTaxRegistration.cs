using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.Taxes;

#region Related declarations

public static class UpdateTaxRegistration
{
    public static IServiceCollection AddUpdateTaxFeature(this IServiceCollection services) => services.AddTransient<TaxesUpdateTaxService>();
}

#endregion
