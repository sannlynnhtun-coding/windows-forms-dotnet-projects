namespace BakeryShop.Features.Business.BakeryShop;

#region Related declarations

public sealed class BakeryShowSettingsService(BakeryShopDatabase database)
{
    public Result<string> ShowSettings() => Result<string>.Success(database.ReadStoreName());
}

#endregion
