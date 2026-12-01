using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Catalog.Products;

public sealed class ProductsDeleteProductService(IDatabaseConnections connections)
{
    public Result<DeleteProductResponse> DeleteProduct(DeleteProductRequest request)
    {
        #region Validate input

        if (request.Code.IsNullOrEmpty())
            return Result<DeleteProductResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction();

            connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM tblStockIn WHERE PROCODE=@code",
                ("@code", request.Code)));

            connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM tblStockOut WHERE PROCODE=@code",
                ("@code", request.Code)));

            if (connection.Execute(
                connection.Sql(
                transaction,
                "DELETE FROM tblProductInfo WHERE PROCODE=@code",
                ("@code", request.Code))) == 0)
                return Result<DeleteProductResponse>.NotFoundError("Product not found.");

            transaction.Commit();

            return Result<DeleteProductResponse>.Success(new(), "Product deleted.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<DeleteProductResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteProductResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
