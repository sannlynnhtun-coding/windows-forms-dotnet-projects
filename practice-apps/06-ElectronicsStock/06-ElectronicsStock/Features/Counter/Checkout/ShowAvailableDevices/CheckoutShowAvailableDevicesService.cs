namespace ElectronicsStock.Features.Counter.Checkout;

public sealed class CheckoutShowAvailableDevicesService(StockCatalog catalog, TechHubSession session)
{
    public Result<ShowAvailableDevicesResponse> ShowAvailableDevices(ShowAvailableDevicesRequest request)
    {
        if (!session.CanOperate)
            return Result<ShowAvailableDevicesResponse>.Failure("SIGN_IN", "Sign in to assign a device.");

        try
        {
            return Result<ShowAvailableDevicesResponse>.Success(new(catalog.ReadAvailableIdentifiers(request.Sku)));
        }
        catch (SqliteException error)
        {
            Trace.TraceError(
                "ShowAvailableDevices failed for SKU {0}. Provider code {1}",
                request.Sku,
                error.SqliteErrorCode);

            return Result<ShowAvailableDevicesResponse>.Failure(
                "DEVICES",
                "Available identifiers could not be loaded. Try again.");
        }
    }
}
