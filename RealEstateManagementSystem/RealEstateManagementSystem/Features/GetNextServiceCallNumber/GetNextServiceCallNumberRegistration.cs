using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetNextServiceCallNumber;

#region Related declarations

public static class GetNextServiceCallNumberRegistration
{
    public static IServiceCollection AddGetNextServiceCallNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextServiceCallNumberService>();
}

#endregion
