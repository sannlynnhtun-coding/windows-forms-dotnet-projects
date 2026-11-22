using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.DeleteProduct;

public sealed class DeleteProductService(IDatabaseConnections connections)
{
    public Result<DeleteProductResponse> Execute(DeleteProductRequest request)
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

            using (var stock = Sql.Command(
                connection,
                transaction,
                "DELETE FROM tblStockIn WHERE PROCODE=@code",
                ("@code", request.Code)))
                stock.ExecuteNonQuery();

            using (var stock = Sql.Command(
                connection,
                transaction,
                "DELETE FROM tblStockOut WHERE PROCODE=@code",
                ("@code", request.Code)))
                stock.ExecuteNonQuery();

            using (var product = Sql.Command(
                connection,
                transaction,
                "DELETE FROM tblProductInfo WHERE PROCODE=@code",
                ("@code", request.Code)))
                if (product.ExecuteNonQuery() == 0)
                    return Result<DeleteProductResponse>.NotFoundError("Product not found.");

            transaction.Commit();

            return Result<DeleteProductResponse>.Success(new(), "Product deleted.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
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
