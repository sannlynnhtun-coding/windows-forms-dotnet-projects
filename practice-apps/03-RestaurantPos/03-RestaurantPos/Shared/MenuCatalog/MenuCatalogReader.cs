namespace RestaurantPos.Shared.MenuCatalog;

public static class MenuCatalogReader
{
    public static IReadOnlyList<MenuRow> Read(IDbConnection connection)
    {
        #region Read the shared menu catalog

        return connection.Query<MenuRow>("SELECT * FROM RestaurantMenu ORDER BY Category,Name").ToList();

        #endregion
    }
}
