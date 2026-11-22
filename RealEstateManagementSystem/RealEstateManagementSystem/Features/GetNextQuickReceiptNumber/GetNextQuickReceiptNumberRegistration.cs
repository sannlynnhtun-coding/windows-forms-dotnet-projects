using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetNextQuickReceiptNumber;

#region Related declarations

public static class GetNextQuickReceiptNumberRegistration
{
    public static IServiceCollection AddGetNextQuickReceiptNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextQuickReceiptNumberService>();
}

#endregion
