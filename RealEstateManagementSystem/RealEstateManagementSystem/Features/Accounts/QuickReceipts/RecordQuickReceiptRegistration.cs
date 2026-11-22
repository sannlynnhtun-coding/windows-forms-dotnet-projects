using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Accounts.QuickReceipts;

#region Related declarations

public static class RecordQuickReceiptRegistration
{
    public static IServiceCollection AddRecordQuickReceiptFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.RECEIPTIT>()
        .AddTransient<QuickReceiptsRecordQuickReceiptService>();
}

#endregion
