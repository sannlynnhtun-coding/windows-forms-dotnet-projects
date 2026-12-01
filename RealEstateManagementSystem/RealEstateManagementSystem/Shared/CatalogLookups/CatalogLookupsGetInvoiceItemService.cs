using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Shared.CatalogLookups;

public sealed class CatalogLookupsGetInvoiceItemService(IDatabaseConnections connections)
{
    public Result<GetInvoiceItemResponse> GetInvoiceItem(GetInvoiceItemRequest request)
    {
        #region Get Invoice Item

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = connection.ReadTable(
                "SELECT i.*,t.TAXPER FROM ItemMaster i LEFT JOIN Tax t ON i.TAXID=t.TAXID WHERE i.ITEMNAME=@name",
                ("@name", request.Name));

            if (rows.Rows.Count == 0)
                return Result<GetInvoiceItemResponse>.NotFoundError("Record not found.");

            return Result<GetInvoiceItemResponse>.Success(new(rows));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetInvoiceItemResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetInvoiceItemResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
