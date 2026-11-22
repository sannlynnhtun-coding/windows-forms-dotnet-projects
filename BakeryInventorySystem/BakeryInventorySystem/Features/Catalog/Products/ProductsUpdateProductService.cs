using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Catalog.Products;

public sealed class ProductsUpdateProductService(IDatabaseConnections connections)
{
    public Result<UpdateProductResponse> UpdateProduct(UpdateProductRequest request)
    {
        #region Validate input

        if (request.Code.IsNullOrEmpty() || request.Name.IsNullOrEmpty()
            || request.Description.IsNullOrEmpty()
            || request.Category.IsNullOrEmpty())
            return Result<UpdateProductResponse>.ValidationError("Complete all required fields.");

        if (request.Category == "Select" || !decimal.TryParse(request.Price, out var price) || price < 0)
            return Result<UpdateProductResponse>.ValidationError("Choose a category and valid price.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction();
            using var command = connection.CreateSqlCommand(
                transaction,
                "UPDATE tblProductInfo SET PRONAME=@name,PRODESC=@description,CATEGORY=@category,PROPRICE=@price WHERE PROCODE=@code",
                ("@code", request.Code),
                ("@name", request.Name),
                ("@description", request.Description),
                ("@category", request.Category),
                ("@price", price));

            if (command.ExecuteNonQuery() == 0)
                return Result<UpdateProductResponse>.NotFoundError("Product not found.");

            transaction.Commit();

            return Result<UpdateProductResponse>.Success(new(), "Product saved.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<UpdateProductResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateProductResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
