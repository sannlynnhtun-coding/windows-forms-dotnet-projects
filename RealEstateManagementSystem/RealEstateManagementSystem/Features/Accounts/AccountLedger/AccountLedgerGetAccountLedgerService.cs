using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Accounts.AccountLedger;

public sealed class AccountLedgerGetAccountLedgerService(IDatabaseConnections connections)
{
    public Result<GetAccountLedgerResponse> GetAccountLedger(GetAccountLedgerRequest request)
    {
        #region Get Account Ledger

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = connection.ReadTable(
                "SELECT LDATE,VOUCHERTYPE,VOCHERNO,DEBIT,CREDIT,EXTRA FROM LedgerPosting WHERE ACCOUNTID=@id ORDER BY LDATE,LEDGERPOSTINGID",
                ("@id", request.Id));
            decimal balance = 0;

            foreach (System.Data.DataRow row in rows.Rows)
            {
                balance += (row["DEBIT"] == DBNull.Value ? 0 : Convert.ToDecimal(row["DEBIT"])) - (row["CREDIT"] == DBNull.Value ? 0 : Convert.ToDecimal(
                    row["CREDIT"]));

                row["EXTRA"] = balance.ToString();
            }

            return Result<GetAccountLedgerResponse>.Success(new(rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetAccountLedgerResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetAccountLedgerResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
