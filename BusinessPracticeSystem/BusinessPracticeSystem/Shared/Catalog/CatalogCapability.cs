using Microsoft.Data.Sqlite;
using Shared;

namespace BusinessPracticeSystem.Shared.Catalog;

public sealed class CatalogCapability
{
    public IReadOnlyList<CatalogProduct> Products(
        SqliteConnection connection,
        SqliteTransaction? transaction,
        string scope,
        string search = "",
        string category = "",
        bool activeOnly = false)
    {
        #region Query only this title's catalog

        using var command = connection.Command(
            transaction,
            "SELECT p.ProductId,p.Sku,p.Name,p.Unit,p.UnitPriceScaled,p.Category,p.Active,p.Revision,(SELECT COALESCE(SUM(b.QuantityScaled),0) FROM StockBalance b WHERE b.ScopeId=p.ScopeId AND b.ProductId=p.ProductId),p.ReorderQuantityScaled FROM Product p WHERE p.ScopeId=@s AND (p.Name LIKE @search OR p.Sku LIKE @search) AND (@category='' OR p.Category=@category) AND (@active=0 OR p.Active=1) ORDER BY p.Name,p.Sku",
            ("@s", scope),
            ("@search", "%" + search + "%"),
            ("@category", category),
            ("@active", activeOnly ? 1 : 0));
        using var reader = command.ExecuteReader();
        var products = new List<CatalogProduct>();

        while (reader.Read())
            products.Add(
                new(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetInt64(4),
                reader.GetString(5),
                reader.GetBoolean(6),
                reader.GetInt64(7),
                reader.GetInt64(8),
                reader.IsDBNull(9) ? null : reader.GetInt64(9)));

        return products.AsReadOnly();

        #endregion
    }

    public CatalogProduct? Product(SqliteConnection connection, SqliteTransaction? transaction, string scope, string id)
    {
        #region Find the selected product within its own scope

        return Products(connection, transaction, scope).FirstOrDefault(product => product.ProductId == id);

        #endregion
    }

    public Result<CatalogIdentity> Save(
        SqliteConnection connection,
        SqliteTransaction transaction,
        CatalogProductInput input)
    {
        #region Validate catalog fields and optimistic revision

        if (input.Sku.IsNullOrEmpty() || input.Name.IsNullOrEmpty() || input.Unit.IsNullOrEmpty())
            return Result<CatalogIdentity>.ValidationError("SKU, name and unit are required.");

        var price = input.Price.PriceScaled();

        if (price.IsError)
            return Result<CatalogIdentity>.FromError(price);

        if (connection.Number(transaction, "SELECT COUNT(*) FROM Scope WHERE ScopeId=@s", ("@s", input.ScopeId)) != 1)
            return Result<CatalogIdentity>.NotFoundError("Practice title scope not found.");

        var id = input.ProductId ?? Guid.NewGuid().ToString();
        var existing = input.ProductId is null ? null : Product(connection, transaction, input.ScopeId, id);

        if (input.ProductId is not null && existing is null)
            return Result<CatalogIdentity>.NotFoundError("Product no longer exists in this title.");

        if (existing is not null && existing.Revision != input.ExpectedRevision)
            return Result<CatalogIdentity>.InvalidDataError("Product changed. Refresh before confirming another edit.");

        #endregion

        #region Save a scoped revision without changing historical receipts

        var revision = existing is null ? 1 : checked(existing.Revision + 1);

        connection.Apply(
            transaction,
            "INSERT INTO Product(ScopeId,ProductId,Sku,Name,Unit,UnitPriceScaled,Category,Active,Revision) VALUES(@s,@id,@sku,@name,@unit,@price,@category,@active,@revision) ON CONFLICT(ScopeId,ProductId) DO UPDATE SET Sku=excluded.Sku,Name=excluded.Name,Unit=excluded.Unit,UnitPriceScaled=excluded.UnitPriceScaled,Category=excluded.Category,Active=excluded.Active,Revision=excluded.Revision",
            ("@s", input.ScopeId),
            ("@id", id),
            ("@sku", input.Sku.Trim().ToUpperInvariant()),
            ("@name", input.Name.Trim()),
            ("@unit", input.Unit.Trim()),
            ("@price", price.Data.Value),
            ("@category", input.Category.Trim()),
            ("@active", input.Active ? 1 : 0),
            ("@revision", revision));

        return Result<CatalogIdentity>.Success(new(id, revision), "Product saved.");

        #endregion
    }

    public Result<CatalogIdentity> SaveBarcode(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string scope,
        string productId,
        string barcode)
    {
        #region Validate and retain the barcode's leading zeros

        if (barcode.IsNullOrEmpty())
            return Result<CatalogIdentity>.ValidationError("Barcode is required.");

        var product = Product(connection, transaction, scope, productId);

        if (product is null)
            return Result<CatalogIdentity>.NotFoundError("Product not found in this title.");

        using (var command = connection.Command(
            transaction,
            "SELECT ProductId FROM ProductIdentifier WHERE ScopeId=@s AND IdentifierType='Barcode' AND Value=@value",
            ("@s", scope),
            ("@value", barcode.Trim())))
        {
            var existing = command.ExecuteScalar() as string;

            if (existing is not null)
            {
                if (existing != productId)
                    return Result<CatalogIdentity>.DuplicateRecordError("Barcode already belongs to another product.");

                return Result<CatalogIdentity>.Success(new(productId, product.Revision));
            }
        }

        connection.Apply(
            transaction,
            "INSERT INTO ProductIdentifier(ScopeId,IdentifierType,Value,ProductId) VALUES(@s,'Barcode',@value,@p)",
            ("@s", scope),
            ("@value", barcode.Trim()),
            ("@p", productId));

        connection.Apply(
            transaction,
            "UPDATE Product SET Revision=Revision+1 WHERE ScopeId=@s AND ProductId=@p",
            ("@s", scope),
            ("@p", productId));

        return Result<CatalogIdentity>.Success(new(productId, product.Revision + 1), "Barcode saved.");

        #endregion
    }

    public CatalogProduct? Barcode(
        SqliteConnection connection,
        SqliteTransaction? transaction,
        string scope,
        string barcode)
    {
        #region Resolve the exact text identifier

        using var command = connection.Command(
            transaction,
            "SELECT ProductId FROM ProductIdentifier WHERE ScopeId=@s AND IdentifierType='Barcode' AND Value=@value",
            ("@s", scope),
            ("@value", barcode.Trim()));
        var id = command.ExecuteScalar() as string;

        return id is null ? null : Product(connection, transaction, scope, id);

        #endregion
    }

    public IReadOnlyList<CatalogParty> Parties(
        SqliteConnection connection,
        SqliteTransaction? transaction,
        string scope,
        string type)
    {
        #region Read scoped customer or supplier records

        using var command = connection.Command(
            transaction,
            "SELECT PartyId,Type,Reference,Name,Revision FROM Party WHERE ScopeId=@s AND Type=@type ORDER BY Name",
            ("@s", scope),
            ("@type", type));
        using var reader = command.ExecuteReader();
        var parties = new List<CatalogParty>();

        while (reader.Read())
            parties.Add(
                new(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetInt64(
                4)));

        return parties.AsReadOnly();

        #endregion
    }

    public Result<CatalogIdentity> SaveParty(
        SqliteConnection connection,
        SqliteTransaction transaction,
        CatalogPartyInput input)
    {
        #region Validate and save the independently owned party capability

        if (input.Type is not ("Customer" or "Supplier" or "Vendor") || input.Reference.IsNullOrEmpty()
            || input.Name.IsNullOrEmpty())
            return Result<CatalogIdentity>.ValidationError("Select a party type and enter a reference and name.");

        var id = input.PartyId ?? Guid.NewGuid().ToString();
        var existing = input.PartyId is null ? null : Parties(connection, transaction, input.ScopeId, input.Type)
            .FirstOrDefault(
            party => party.Id == id);

        if (input.PartyId is not null && existing is null)
            return Result<CatalogIdentity>.NotFoundError("Party not found.");

        if (existing is not null && existing.Revision != input.ExpectedRevision)
            return Result<CatalogIdentity>.InvalidDataError("Party changed. Refresh before editing.");

        var revision = existing is null ? 1 : checked(existing.Revision + 1);

        connection.Apply(
            transaction,
            "INSERT INTO Party(ScopeId,PartyId,Type,Reference,Name,Revision) VALUES(@s,@id,@type,@reference,@name,@revision) ON CONFLICT(ScopeId,PartyId) DO UPDATE SET Reference=excluded.Reference,Name=excluded.Name,Revision=excluded.Revision",
            ("@s", input.ScopeId),
            ("@id", id),
            ("@type", input.Type),
            ("@reference", input.Reference.Trim()),
            ("@name", input.Name.Trim()),
            ("@revision", revision));

        return Result<CatalogIdentity>.Success(new(id, revision), "Party saved.");

        #endregion
    }
}
