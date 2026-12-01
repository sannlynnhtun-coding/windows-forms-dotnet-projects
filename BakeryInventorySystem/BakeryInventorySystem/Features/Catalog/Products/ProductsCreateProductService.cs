using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Catalog.Products;

public sealed class ProductsCreateProductService(IDatabaseConnections connections)
{
    public Result<CreateProductResponse> CreateProduct(CreateProductRequest request)
    {
        #region Validate input

        if (request.Code.IsNullOrEmpty() || request.Name.IsNullOrEmpty()
            || request.Description.IsNullOrEmpty()
            || request.Category.IsNullOrEmpty())
            return Result<CreateProductResponse>.ValidationError("Complete all required fields.");

        if (request.Category == "Select" || !decimal.TryParse(request.Price, out var price) || price < 0)
            return Result<CreateProductResponse>.ValidationError("Choose a category and valid price.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction();

            if (connection.Execute(
                connection.Sql(
                transaction,
                "UPDATE tblAutoNumber SET INCNUM=INCNUM+1 WHERE ID=2")) == 0)
                return Result<CreateProductResponse>.NotFoundError("Product sequence missing.");

            var command = connection.Sql(
                transaction,
                "INSERT INTO tblProductInfo(PROCODE,PRONAME,PRODESC,CATEGORY,PROPRICE,PROQTY) VALUES(@code,@name,@description,@category,@price,0)",
                ("@code", request.Code),
                ("@name", request.Name),
                ("@description", request.Description),
                ("@category", request.Category),
                ("@price", price));

            if (connection.Execute(command) == 0)
                return Result<CreateProductResponse>.NotFoundError("Product not found.");

            transaction.Commit();

            return Result<CreateProductResponse>.Success(new(), "Product saved.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<CreateProductResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateProductResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
