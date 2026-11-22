using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Catalog.Products;

public sealed class ProductsGetProductsService(IDatabaseConnections connections)
{
    public Result<GetProductsResponse> GetProducts(GetProductsRequest request)
    {
        #region Get Products

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT PROCODE AS ProductCode,(PRONAME+' '+PRODESC) AS Product,CATEGORY AS Category,PROPRICE AS Price,PROQTY AS Quantity FROM tblProductInfo WHERE (PROCODE+' '+PRONAME+' '+PRODESC+' '+CATEGORY) LIKE @search",
                ("@search", "%" + request.Search + "%"));

            return Result<GetProductsResponse>.Success(new(table));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetProductsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetProductsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
