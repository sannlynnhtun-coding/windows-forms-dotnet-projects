using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.CreateSaleInvoice;

public sealed class CreateSaleInvoiceService(IDatabaseConnections connections)
{
    public Result<CreateSaleInvoiceResponse> Execute(CreateSaleInvoiceRequest request)
    {
        #region Validate input

        if (request.AccountName.IsNullOrEmpty() || request.Lines is null || request.Lines.Count == 0)
            return Result<CreateSaleInvoiceResponse>.ValidationError(
                "Choose an account and add at least one invoice line.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var transaction = connection.BeginTransaction();
            int account;

            using (var lookup = Sql.Command(
                connection,
                transaction,
                "SELECT ACCOUNTID FROM Account WHERE ACCOUNTNAME=@name",
                ("@name", request.AccountName)))
            {
                var value = lookup.ExecuteScalar();

                if (value is null)
                    return Result<CreateSaleInvoiceResponse>.NotFoundError("Account not found.");

                account = Convert.ToInt32(value);
            }

            int id = RecordNumbers.Next(connection, transaction, "SaleMaster", "SALEMASTERID");
            decimal total = 0, taxTotal = 0, discountTotal = 0;
            var validated = new System.Collections.Generic.List<(CreateSaleInvoiceLine Input, DataRow Item, InvoiceAmounts Amount)>();

            foreach (var line in request.Lines)
            {
                var rows = Sql.Read(
                    connection,
                    transaction,
                    "SELECT i.*,t.TAXPER FROM ItemMaster i LEFT JOIN Tax t ON i.TAXID=t.TAXID WHERE i.ITEMID=@id",
                    ("@id", line.ItemId));

                if (rows.Rows.Count == 0)
                    return Result<CreateSaleInvoiceResponse>.NotFoundError("Invoice item not found.");

                var item = rows.Rows[0];
                var result = InvoiceRules.Calculate(
                    line.Quantity,
                    line.Rate,
                    Convert.ToString(item["TAXPER"] == DBNull.Value ? 0 : item["TAXPER"]),
                    line.DiscountPercent);

                if (result.IsError)
                    return Result<CreateSaleInvoiceResponse>.ValidationError(result.Message);

                var amount = result.Data;

                validated.Add((line, item, amount));

                total = checked(total + amount.Amount);

                taxTotal = checked(taxTotal + amount.Tax);

                discountTotal = checked(discountTotal + amount.Discount);
            }

            if (total != decimal.Truncate(total) || total > int.MaxValue)
                return Result<CreateSaleInvoiceResponse>.ValidationError(
                    "This database requires ledger totals to be whole amounts within its integer range.");

            if (!decimal.TryParse(request.Paid.IsNullOrEmpty() ? "0" : request.Paid, out var paid)
                || paid < 0
                || paid > total
                || paid != decimal.Truncate(paid))
                return Result<CreateSaleInvoiceResponse>.ValidationError(
                    "Enter a whole payment between zero and the invoice total.");

            using (var header = Sql.Command(
                connection,
                transaction,
                "INSERT INTO SaleMaster(SALEMASTERID,SALEDATE,SALETYPE,CREDITDATE,ACCOUNTID,ACCOUNTNAME,GRANDTOTAL,TOTAL,TAX,DISCOUNT,LRNO,TRANSPORTCOMPANY,PAID,PAYMENTDUE) VALUES(@0,@1,@2,@3,@4,@5,@6,@7,@8,@9,@10,@11,@12,@13)",
                ("@0", id),
                ("@1", request.Date),
                ("@2", "VAT INVOICE"),
                ("@3", request.CreditDate),
                ("@4", account),
                ("@5", request.AccountName),
                ("@6", total),
                ("@7", total),
                ("@8", taxTotal),
                ("@9", discountTotal),
                ("@10", request.LrNumber),
                ("@11", request.Transport),
                ("@12", paid),
                ("@13", total - paid)))
                header.ExecuteNonQuery();

            int serial = 0;

            foreach (var line in validated)
            {
                int rowId = RecordNumbers.Next(connection, transaction, "SaleDetail", "SALEDETAILID"), inventoryId = RecordNumbers.Next(
                    connection,
                    transaction,
                    "INVENTORY",
                    "INVENTORYID");
                var amount = line.Amount;
                var item = line.Item;

                using (var detail = Sql.Command(
                    connection,
                    transaction,
                    "INSERT INTO SaleDetail(SALEDETAILID,SALEMASTERID,ITEMID,ITEMNAME,SERIALNO,MODELNO,QTY,RATE,BASICAMOUNT,NETAMOUNT,UNITID,UNITNAME,TAXID,TAXNAME,TAXAMOUNT,DISCOUNT,AMOUNT,SLNO,DISCOUNTPER) VALUES(@0,@1,@2,@3,@4,@5,@6,@7,@8,@9,@10,@11,@12,@13,@14,@15,@16,@17,@18)",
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
                    ("@18", amount.DiscountPercent)))
                    detail.ExecuteNonQuery();

                using (var inventory = Sql.Command(
                    connection,
                    transaction,
                    "INSERT INTO INVENTORY(INVENTORYID,INVENTORYDATE,VOUCHERTYPE,VOUCHERNO,ITEMID,ITEMNAME,INQTY,OUTQTY) VALUES(@inventory,@date,@kind,@id,@item,@name,@in,@out)",
                    ("@inventory", inventoryId),
                    ("@date", request.Date),
                    ("@kind", "VAT INVOICE"),
                    ("@id", id),
                    ("@item", line.Input.ItemId),
                    ("@name", item["ITEMNAME"]),
                    ("@in", 0),
                    ("@out", amount.Quantity)))
                    inventory.ExecuteNonQuery();
            }

            int posting = RecordNumbers.Next(connection, transaction, "LedgerPosting", "LEDGERPOSTINGID");

            using (var ledger = Sql.Command(
                connection,
                transaction,
                "INSERT INTO LedgerPosting(LEDGERPOSTINGID,LDATE,ACCOUNTID,ACCOUNTNAME,VOUCHERTYPE,VOCHERNO,DEBIT,CREDIT) VALUES(@posting,@date,@account,@name,@kind,@id,@debit,@credit)",
                ("@posting", posting),
                ("@date", request.Date),
                ("@account", account),
                ("@name", request.AccountName),
                ("@kind", "VAT INVOICE"),
                ("@id", id),
                ("@debit", (int)total),
                ("@credit", 0)))
                ledger.ExecuteNonQuery();

            if (paid > 0)
            {
                posting = RecordNumbers.Next(connection, transaction, "LedgerPosting", "LEDGERPOSTINGID");

                using var payment = Sql.Command(
                    connection,
                    transaction,
                    "INSERT INTO LedgerPosting(LEDGERPOSTINGID,LDATE,ACCOUNTID,ACCOUNTNAME,VOUCHERTYPE,VOCHERNO,DEBIT,CREDIT) VALUES(@posting,@date,@account,@name,'VATINVOICE INSTANT PAYMENT',@id,0,@paid)",
                    ("@posting", posting),
                    ("@date", request.Date),
                    ("@account", account),
                    ("@name", request.AccountName),
                    ("@id", id),
                    ("@paid", (int)paid));

                payment.ExecuteNonQuery();
            }

            transaction.Commit();

            return Result<CreateSaleInvoiceResponse>.Success(new(id, total), "Invoice saved.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<CreateSaleInvoiceResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateSaleInvoiceResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
