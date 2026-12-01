using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Purchasing.PurchaseInvoices;

public sealed class PurchaseInvoicesCreatePurchaseInvoiceService(IDatabaseConnections connections)
{
    public Result<CreatePurchaseInvoiceResponse> CreatePurchaseInvoice(CreatePurchaseInvoiceRequest request)
    {
        #region Validate input

        if (request.AccountName.IsNullOrEmpty() || request.Lines is null || request.Lines.Count == 0)
            return Result<CreatePurchaseInvoiceResponse>.ValidationError(
                "Choose an account and add at least one invoice line.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var transaction = connection.BeginTransaction();
            int account;

            {
                var value = connection.ExecuteScalar(
                    connection.Sql(
                transaction,
                "SELECT ACCOUNTID FROM Account WHERE ACCOUNTNAME=@name",
                ("@name", request.AccountName)));

                if (value is null)
                    return Result<CreatePurchaseInvoiceResponse>.NotFoundError("Account not found.");

                account = Convert.ToInt32(value);
            }

            int id = connection.NextRecordNumber(transaction, "PurchaseMaster", "PURCHASEMASTERID");
            decimal total = 0, taxTotal = 0, discountTotal = 0;
            var validated = new System.Collections.Generic.List<(CreatePurchaseInvoiceLine Input, DataRow Item, InvoiceAmounts Amount)>();

            foreach (var line in request.Lines)
            {
                var rows = connection.ReadTable(
                    transaction,
                    "SELECT i.*,t.TAXPER FROM ItemMaster i LEFT JOIN Tax t ON i.TAXID=t.TAXID WHERE i.ITEMID=@id",
                    ("@id", line.ItemId));

                if (rows.Rows.Count == 0)
                    return Result<CreatePurchaseInvoiceResponse>.NotFoundError("Invoice item not found.");

                var item = rows.Rows[0];
                var result = InvoiceRules.Calculate(
                    line.Quantity,
                    line.Rate,
                    Convert.ToString(item["TAXPER"] == DBNull.Value ? 0 : item["TAXPER"]),
                    line.DiscountPercent);

                if (result.IsError)
                    return Result<CreatePurchaseInvoiceResponse>.ValidationError(result.Message);

                var amount = result.Data;

                validated.Add((line, item, amount));

                total = checked(total + amount.Amount);

                taxTotal = checked(taxTotal + amount.Tax);

                discountTotal = checked(discountTotal + amount.Discount);
            }

            if (total != decimal.Truncate(total) || total > int.MaxValue)
                return Result<CreatePurchaseInvoiceResponse>.ValidationError(
                    "This database requires ledger totals to be whole amounts within its integer range.");

            connection.Execute(
                connection.Sql(
                transaction,
                "INSERT INTO PurchaseMaster(PURCHASEMASTERID,PURCHASEDATE,PURCHASETYPE,CREDITDATE,ACCOUNTID,ACCOUNTNAME,GRANDTOTAL,TOTAL,TAX,DISCOUNT,LRNO,TRANSPORTCOMPANY,VENDORINVOICEDATE,VENDORINVOICENO) VALUES(@0,@1,@2,@3,@4,@5,@6,@7,@8,@9,@10,@11,@12,@13)",
                ("@0", id),
                ("@1", request.Date),
                ("@2", "PURCHASE INVOICE"),
                ("@3", request.CreditDate),
                ("@4", account),
                ("@5", request.AccountName),
                ("@6", total),
                ("@7", total),
                ("@8", taxTotal),
                ("@9", discountTotal),
                ("@10", request.LrNumber),
                ("@11", request.Transport),
                ("@12", request.VendorDate),
                ("@13", request.VendorNumber)));

            int serial = 0;

            foreach (var line in validated)
            {
                int rowId = connection.NextRecordNumber(transaction, "PurchaseDetail", "PURCHASEDETAILID"), inventoryId = connection.NextRecordNumber(
                    transaction,
                    "INVENTORY",
                    "INVENTORYID");
                var amount = line.Amount;
                var item = line.Item;

                connection.Execute(
                    connection.Sql(
                    transaction,
                    "INSERT INTO PurchaseDetail(PURCHASEDETAILID,PURCHASEMASTERID,ITEMID,ITEMNAME,SERIALNO,MODELNO,QTY,RATE,BASICAMOUNT,NETAMOUNT,UNITID,UNITNAME,TAXID,TAXNAME,TAXAMOUNT,DISCOUNT,AMOUNT,SLNO,DISCOUNTPER) VALUES(@0,@1,@2,@3,@4,@5,@6,@7,@8,@9,@10,@11,@12,@13,@14,@15,@16,@17,@18)",
                    ("@0", rowId),
                    ("@1", id),
                    ("@2", line.Input.ItemId),
                    ("@3", item["ITEMNAME"]),
                    ("@4", line.Input.SerialNumber),
                    ("@5", line.Input.ModelNumber),
                    ("@6", amount.Quantity),
                    ("@7", amount.Rate),
                    ("@8", amount.Basic),
                    ("@9", amount.Net),
                    ("@10", item["UNITID"]),
                    ("@11", item["UNITNAME"]),
                    ("@12", item["TAXID"]),
                    ("@13", item["TAXNAME"]),
                    ("@14", amount.Tax),
                    ("@15", amount.Discount),
                    ("@16", amount.Amount),
                    ("@17", ++serial),
                    ("@18", amount.DiscountPercent)));

                connection.Execute(
                    connection.Sql(
                    transaction,
                    "INSERT INTO INVENTORY(INVENTORYID,INVENTORYDATE,VOUCHERTYPE,VOUCHERNO,ITEMID,ITEMNAME,INQTY,OUTQTY) VALUES(@inventory,@date,@kind,@id,@item,@name,@in,@out)",
                    ("@inventory", inventoryId),
                    ("@date", request.Date),
                    ("@kind", "PURCHASE INVOICE"),
                    ("@id", id),
                    ("@item", line.Input.ItemId),
                    ("@name", item["ITEMNAME"]),
                    ("@in", amount.Quantity),
                    ("@out", 0)));
            }

            int posting = connection.NextRecordNumber(transaction, "LedgerPosting", "LEDGERPOSTINGID");

            connection.Execute(
                connection.Sql(
                transaction,
                "INSERT INTO LedgerPosting(LEDGERPOSTINGID,LDATE,ACCOUNTID,ACCOUNTNAME,VOUCHERTYPE,VOCHERNO,DEBIT,CREDIT) VALUES(@posting,@date,@account,@name,@kind,@id,@debit,@credit)",
                ("@posting", posting),
                ("@date", request.Date),
                ("@account", account),
                ("@name", request.AccountName),
                ("@kind", "PURCHASE INVOICE"),
                ("@id", id),
                ("@debit", 0),
                ("@credit", (int)total)));

            transaction.Commit();

            return Result<CreatePurchaseInvoiceResponse>.Success(new(id, total), "Invoice saved.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<CreatePurchaseInvoiceResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreatePurchaseInvoiceResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
