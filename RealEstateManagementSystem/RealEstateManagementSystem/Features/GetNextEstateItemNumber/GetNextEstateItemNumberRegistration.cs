using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetNextEstateItemNumber;

#region Related declarations

public static class GetNextEstateItemNumberRegistration
{
    public static IServiceCollection AddGetNextEstateItemNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextEstateItemNumberService>();
}

#endregion
