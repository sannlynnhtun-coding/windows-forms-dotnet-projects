using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.RecordQuickReceipt;

public sealed class RecordQuickReceiptService(IDatabaseConnections connections)
{
    public Result<RecordQuickReceiptResponse> Execute(RecordQuickReceiptRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.Amount, out int amount) || amount <= 0)
            return Result<RecordQuickReceiptResponse>.ValidationError(
                "Enter a positive whole amount, as required by this database.");

        if (request.PaymentMode is not ("Cash" or "Cheque"))
            return Result<RecordQuickReceiptResponse>.ValidationError("Choose Cash or Cheque.");

        if (request.PaymentMode == "Cheque" && request.ChequeNumber.IsNullOrEmpty())
            return Result<RecordQuickReceiptResponse>.ValidationError("Enter a cheque number.");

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
                    return Result<RecordQuickReceiptResponse>.NotFoundError("Account not found.");

                account = Convert.ToInt32(value);
            }

            int number;

            using (var next = Sql.Command(
                connection,
                transaction,
                "SELECT MAX(VOCHERNO) FROM LedgerPosting WHERE VOUCHERTYPE=@kind",
                ("@kind", "QUICK RECEIPT")))
            {
                var value = next.ExecuteScalar();

                number = value is null || value == DBNull.Value ? 1 : checked(Convert.ToInt32(value) + 1);
            }

            int posting = RecordNumbers.Next(connection, transaction, "LedgerPosting", "LEDGERPOSTINGID");

            using (var insert = Sql.Command(
                connection,
                transaction,
                "INSERT INTO LedgerPosting(LEDGERPOSTINGID,LDATE,ACCOUNTID,ACCOUNTNAME,VOUCHERTYPE,VOCHERNO,DEBIT,CREDIT,EXTRA,EXTRA1) VALUES(@posting,@date,@account,@name,@kind,@number,@debit,@credit,@cheque,@chequedate)",
                ("@posting", posting),
                ("@date", request.Date),
                ("@account", account),
                ("@name", request.AccountName),
                ("@kind", "QUICK RECEIPT"),
                ("@number", number),
                ("@debit", 0),
                ("@credit", amount),
                ("@cheque", request.PaymentMode == "Cheque" ? request.ChequeNumber : ""),
                ("@chequedate", request.PaymentMode == "Cheque" ? request.ChequeDate.ToString("yyyy-MM-dd") : "")))
                insert.ExecuteNonQuery();

            transaction.Commit();

            return Result<RecordQuickReceiptResponse>.Success(new(number, posting), "Recorded successfully.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<RecordQuickReceiptResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<RecordQuickReceiptResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
