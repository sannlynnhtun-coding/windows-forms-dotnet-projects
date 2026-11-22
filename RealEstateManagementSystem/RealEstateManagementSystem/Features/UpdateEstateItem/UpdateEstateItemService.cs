using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.UpdateEstateItem;

public sealed class UpdateEstateItemService(IDatabaseConnections connections)
{
    public Result<UpdateEstateItemResponse> Execute(UpdateEstateItemRequest request)
    {
        #region Execute

        if (request.Name.IsNullOrEmpty())
            return Result<UpdateEstateItemResponse>.ValidationError("Enter an item name.");

        if (!decimal.TryParse(request.PurchaseRate, out var purchase) || purchase < 0
            || !decimal.TryParse(request.SaleRate, out var sale)
            || sale < 0
            || !decimal.TryParse(request.Mrp, out var mrp)
            || mrp < 0
            || !int.TryParse(request.OpeningStock, out var opening)
            || opening < 0
            || !decimal.TryParse(request.MinimumQuantity, out var minimum)
            || minimum < 0)
            return Result<UpdateEstateItemResponse>.ValidationError("Enter valid prices and quantities.");

        decimal conversion = 0;

        if (!request.ConversionFactor.IsNullOrEmpty()
            && (!decimal.TryParse(request.ConversionFactor, out conversion) || conversion < 0))
            return Result<UpdateEstateItemResponse>.ValidationError("Enter a valid conversion factor.");

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var transaction = connection.BeginTransaction();

            int Lookup(string table, string key, string label, string name)
            {
                #region Prepare operation data

                using var command = Sql.Command(
                    connection,
                    transaction,
                    "SELECT [" + key + "] FROM [" + table + "] WHERE [" + label + "]=@name",
                    ("@name", name));
                var value = command.ExecuteScalar();

                #endregion

                #region Return operation result

                return value is null ? 0 : Convert.ToInt32(value);

                #endregion
            }

            int group = Lookup("ProductGroup", "GROUPID", "GROUPNAME", request.Group), company = Lookup(
                "ProductCompany",
                "PRODUCTCOMPANYID",
                "PRODUCTCOMPANYNAME",
                request.Company), unit = Lookup(
                    "Unit",
                    "UNITID",
                    "UNITNAME",
                    request.Unit), tax = Lookup(
                        "Tax",
                        "TAXID",
                        "TAXNAME",
                        request.Tax);

            if (group == 0 || company == 0 || unit == 0 || tax == 0)
                return Result<UpdateEstateItemResponse>.InvalidDataError("Select a valid group, company, unit and tax.");

            int alternate = request.AlternateUnit.IsNullOrEmpty() ? 0 : Lookup(
                "Unit",
                "UNITID",
                "UNITNAME",
                request.AlternateUnit);

            if (!int.TryParse(request.Id, out int id) || id <= 0)
                return Result<UpdateEstateItemResponse>.ValidationError("Select an item.");

            using (var item = Sql.Command(
                connection,
                transaction,
                "UPDATE ItemMaster SET ITEMNAME=@ITEMNAME,GROUPID=@GROUPID,GROUPNAME=@GROUPNAME,PRODUCTCOMPANYID=@PRODUCTCOMPANYID,PRODUCTCOMPANYNAME=@PRODUCTCOMPANYNAME,UNITID=@UNITID,UNITNAME=@UNITNAME,TAXID=@TAXID,TAXNAME=@TAXNAME,PURCHASERATE=@PURCHASERATE,SALERATE=@SALERATE,MRP=@MRP,OPSTOCK=@OPSTOCK,OPSTOCKVALUE=@OPSTOCKVALUE,MINIMUMQTY=@MINIMUMQTY,ALTUNITID=@ALTUNITID,ALTUNITNAME=@ALTUNITNAME,CONVERSIONFACTOR=@CONVERSIONFACTOR,MAINTAINBATCH=@MAINTAINBATCH WHERE ITEMID=@ITEMID",
                ("@ITEMID", id),
                ("@ITEMNAME", request.Name),
                ("@GROUPID", group),
                ("@GROUPNAME", request.Group),
                ("@PRODUCTCOMPANYID", company),
                ("@PRODUCTCOMPANYNAME", request.Company),
                ("@UNITID", unit),
                ("@UNITNAME", request.Unit),
                ("@TAXID", tax),
                ("@TAXNAME", request.Tax),
                ("@PURCHASERATE", purchase),
                ("@SALERATE", sale),
                ("@MRP", mrp),
                ("@OPSTOCK", opening),
                ("@OPSTOCKVALUE", checked(purchase * opening)),
                ("@MINIMUMQTY", minimum),
                ("@ALTUNITID", alternate),
                ("@ALTUNITNAME", request.AlternateUnit),
                ("@CONVERSIONFACTOR", conversion),
                ("@MAINTAINBATCH", request.MaintainBatch ? "true" : "false")))
                if (item.ExecuteNonQuery() == 0)
                    return Result<UpdateEstateItemResponse>.NotFoundError("Item not found.");

            using (var old = Sql.Command(
                connection,
                transaction,
                "DELETE FROM INVENTORY WHERE ITEMID=@id AND VOUCHERTYPE='OPENING STOCK'",
                ("@id", id)))
                old.ExecuteNonQuery();

            if (opening > 0)
            {
                int inventory = RecordNumbers.Next(connection, transaction, "INVENTORY", "INVENTORYID");
                using var stock = Sql.Command(
                    connection,
                    transaction,
                    "INSERT INTO INVENTORY(INVENTORYID,INVENTORYDATE,VOUCHERTYPE,VOUCHERNO,ITEMID,ITEMNAME,INQTY,OUTQTY) VALUES(@inventory,@date,'OPENING STOCK',@id,@id,@name,@qty,0)",
                    ("@inventory", inventory),
                    ("@date", DateTime.Today),
                    ("@id", id),
                    ("@name", request.Name),
                    ("@qty", opening));

                stock.ExecuteNonQuery();
            }

            transaction.Commit();

            return Result<UpdateEstateItemResponse>.Success(new(id), "Item saved.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<UpdateEstateItemResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateEstateItemResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
