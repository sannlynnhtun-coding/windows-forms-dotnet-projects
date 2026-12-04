using RestaurantPos.Shared.Database;

namespace RestaurantPos.Features.Catalog.Menu;

public sealed class MenuShowMenuService(RestaurantPosDatabase database)
{
    public Result<IReadOnlyList<MenuRow>> ShowMenu()
    {
        #region Read the menu for maintenance

        using var connection = database.OpenRestaurant();
        var menu = MenuCatalogReader.Read(connection);

        return Result<IReadOnlyList<MenuRow>>.Success(menu);

        #endregion
    }
}
