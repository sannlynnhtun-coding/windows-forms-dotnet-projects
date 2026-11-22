using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetNextQuickPaymentNumber;

#region Related declarations

public static class GetNextQuickPaymentNumberRegistration
{
    public static IServiceCollection AddGetNextQuickPaymentNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextQuickPaymentNumberService>();
}

#endregion
