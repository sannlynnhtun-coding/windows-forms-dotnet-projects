using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.DeleteTax;

#region Related declarations

public static class DeleteTaxRegistration
{
    public static IServiceCollection AddDeleteTaxFeature(this IServiceCollection services) => services.AddTransient<DeleteTaxService>();
}

#endregion
