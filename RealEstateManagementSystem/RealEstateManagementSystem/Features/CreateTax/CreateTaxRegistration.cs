using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CreateTax;

#region Related declarations

public static class CreateTaxRegistration
{
    public static IServiceCollection AddCreateTaxFeature(this IServiceCollection services) => services.AddTransient<CreateTaxService>();
}

#endregion
