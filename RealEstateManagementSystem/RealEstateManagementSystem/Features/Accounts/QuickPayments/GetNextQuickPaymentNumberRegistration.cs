using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Accounts.QuickPayments;

#region Related declarations

public static class GetNextQuickPaymentNumberRegistration
{
    public static IServiceCollection AddGetNextQuickPaymentNumberFeature(this IServiceCollection services) => services.AddTransient<QuickPaymentsGetNextQuickPaymentNumberService>();
}

#endregion
