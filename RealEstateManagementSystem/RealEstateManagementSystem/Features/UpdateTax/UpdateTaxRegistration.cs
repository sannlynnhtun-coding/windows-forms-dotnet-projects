using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.UpdateTax;

#region Related declarations

public static class UpdateTaxRegistration
{
    public static IServiceCollection AddUpdateTaxFeature(this IServiceCollection services) => services.AddTransient<UpdateTaxService>();
}

#endregion
