namespace BakeryShop.Features.Business.BakeryShop;

public sealed class BakerySaveSettingsService(BakeryShopDatabase database)
{
    public Result<bool> SaveSettings(string storeName)
    {
        #region Preserve the existing store-name preference

        var name = storeName?.Trim();

        if (name.IsNullOrEmpty() || name.Length > 100)
            return Result<bool>.Failure("INVALID_STORE_NAME", "Enter a store name of up to 100 characters.");

        database.SaveStoreName(name);

        return Result<bool>.Success(true);

        #endregion
    }
}
