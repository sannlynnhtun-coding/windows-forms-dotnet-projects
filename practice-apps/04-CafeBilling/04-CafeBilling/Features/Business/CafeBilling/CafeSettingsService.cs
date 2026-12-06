namespace CafeBilling.Features.Business.CafeBilling;

public sealed class CafeSettingsService(CafeBillingDatabase database)
{
    public Result<string> ReadStoreName() => Result<string>.Success(database.ReadStoreName());

    public Result<bool> SaveStoreName(string name)
    {
        #region Preserve the store name as the existing application setting

        if (string.IsNullOrWhiteSpace(name))
            return Result<bool>.Failure("STORE_NAME_REQUIRED", "Enter a store name.");

        database.SaveStoreName(name);

        return Result<bool>.Success(true);

        #endregion
    }
}
