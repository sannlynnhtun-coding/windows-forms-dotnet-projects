using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Accounts.QuickPayments;

public sealed class QuickPaymentsRecordQuickPaymentService(IDatabaseConnections connections)
{
    public Result<RecordQuickPaymentResponse> RecordQuickPayment(RecordQuickPaymentRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.Amount, out int amount) || amount <= 0)
            return Result<RecordQuickPaymentResponse>.ValidationError(
                "Enter a positive whole amount, as required by this database.");

        if (request.PaymentMode is not ("Cash" or "Cheque"))
            return Result<RecordQuickPaymentResponse>.ValidationError("Choose Cash or Cheque.");

        if (request.PaymentMode == "Cheque" && request.ChequeNumber.IsNullOrEmpty())
            return Result<RecordQuickPaymentResponse>.ValidationError("Enter a cheque number.");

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
                    return Result<RecordQuickPaymentResponse>.NotFoundError("Account not found.");

                account = Convert.ToInt32(value);
            }

            int number;

            {
                var value = connection.ExecuteScalar(
                    connection.Sql(
                transaction,
                "SELECT MAX(VOCHERNO) FROM LedgerPosting WHERE VOUCHERTYPE=@kind",
                ("@kind", "QUICK PAYMENT")));

                number = value is null || value == DBNull.Value ? 1 : checked(Convert.ToInt32(value) + 1);
            }

            int posting = connection.NextRecordNumber(transaction, "LedgerPosting", "LEDGERPOSTINGID");

            connection.Execute(
                connection.Sql(
                transaction,
                "INSERT INTO LedgerPosting(LEDGERPOSTINGID,LDATE,ACCOUNTID,ACCOUNTNAME,VOUCHERTYPE,VOCHERNO,DEBIT,CREDIT,EXTRA,EXTRA1) VALUES(@posting,@date,@account,@name,@kind,@number,@debit,@credit,@cheque,@chequedate)",
                ("@posting", posting),
                ("@date", request.Date),
                ("@account", account),
                ("@name", request.AccountName),
                ("@kind", "QUICK PAYMENT"),
                ("@number", number),
                ("@debit", amount),
                ("@credit", 0),
                ("@cheque", request.PaymentMode == "Cheque" ? request.ChequeNumber : ""),
                ("@chequedate", request.PaymentMode == "Cheque" ? request.ChequeDate.ToString("yyyy-MM-dd") : "")));

            transaction.Commit();

            return Result<RecordQuickPaymentResponse>.Success(new(number, posting), "Recorded successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<RecordQuickPaymentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<RecordQuickPaymentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
