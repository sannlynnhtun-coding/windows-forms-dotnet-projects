using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Accounts.QuickReceipts;

#region Related declarations

public static class GetNextQuickReceiptNumberRegistration
{
    public static IServiceCollection AddGetNextQuickReceiptNumberFeature(this IServiceCollection services) => services.AddTransient<QuickReceiptsGetNextQuickReceiptNumberService>();
}

#endregion
