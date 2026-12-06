namespace CafeBilling.Features.Catalog.Products;

public sealed class ProductsSaveVariantService(
    CafeBillingDatabase database,
    CafeSession session,
    ProductsSaveVariantTask task)
{
    public Result<bool> SaveVariant(SaveVariantRequest request)
    {
        #region Validate the owner's update

        var validation = task.Validate(request, session);

        if (validation.IsFailure)
            return validation.ForwardFailure<bool, bool>("SaveVariant", "Validate");

        #endregion

        #region Save the selected variant

        using var connection = database.OpenCafe();
        var saved = task.Save(connection, request);

        if (saved.IsFailure)
            return saved.ForwardFailure<bool, bool>("SaveVariant", "Save");

        Trace.TraceInformation("SaveVariant saved variant {0}", request.VariantId);

        return saved;

        #endregion
    }
}
