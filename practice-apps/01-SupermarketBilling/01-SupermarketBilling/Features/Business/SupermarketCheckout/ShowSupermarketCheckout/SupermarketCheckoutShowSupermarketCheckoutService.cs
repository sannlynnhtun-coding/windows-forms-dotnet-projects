using SupermarketBilling.Shared.Database;

namespace SupermarketBilling.Features.Business.SupermarketCheckout;

public sealed class SupermarketCheckoutShowSupermarketCheckoutService
{
    private readonly SupermarketDatabase _database;

    public SupermarketCheckoutShowSupermarketCheckoutService(SupermarketDatabase database)
    {
        _database = database;
    }

    public Result<ShowSupermarketCheckoutResponse> ShowSupermarketCheckout(ShowSupermarketCheckoutRequest request)
    {
        #region Load products from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ProductId, Sku, Name, UnitPriceMinor, StockQty FROM Product ORDER BY Name;";

        var products = new List<SupermarketProductDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            products.Add(new SupermarketProductDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt64(3),
                reader.GetInt32(4)));
        }

        #endregion

        return Result<ShowSupermarketCheckoutResponse>.Success(
            new ShowSupermarketCheckoutResponse(products));
    }
}
