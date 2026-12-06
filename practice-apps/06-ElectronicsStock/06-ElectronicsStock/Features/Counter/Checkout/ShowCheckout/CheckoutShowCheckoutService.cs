namespace ElectronicsStock.Features.Counter.Checkout;

public sealed class CheckoutShowCheckoutService(StockCatalog catalog, TechHubSession session)
{
    public Result<ShowCheckoutResponse> ShowCheckout()
    {
        if (!session.CanOperate)
            return Result<ShowCheckoutResponse>.Failure("SIGN_IN", "Sign in to view the checkout catalog.");

        try
        {
            return Result<ShowCheckoutResponse>.Success(new(catalog.Read()));
        }
        catch (SqliteException error)
        {
            Trace.TraceError("ShowCheckout failed. Provider code {0}", error.SqliteErrorCode);

            return Result<ShowCheckoutResponse>.Failure("CATALOG", "The checkout catalog could not be loaded.");
        }
    }
}
