using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Catalog.Items;

public sealed class ItemsGetEstateItemsService(IDatabaseConnections connections)
{
    public Result<GetEstateItemsResponse> GetEstateItems(GetEstateItemsRequest request)
    {
        #region Get Estate Items

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = connection.ReadTable(
                "SELECT ITEMID,ITEMNAME,GROUPNAME,PRODUCTCOMPANYNAME,TAXNAME,UNITNAME,PURCHASERATE,SALERATE,MRP FROM ItemMaster WHERE (@name='' OR ITEMNAME=@name) AND (@company='' OR PRODUCTCOMPANYNAME=@company) AND (@group='' OR GROUPNAME=@group)",
                ("@name", request.Name),
                ("@company", request.Company),
                ("@group", request.Group));

            return Result<GetEstateItemsResponse>.Success(new(rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetEstateItemsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEstateItemsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
