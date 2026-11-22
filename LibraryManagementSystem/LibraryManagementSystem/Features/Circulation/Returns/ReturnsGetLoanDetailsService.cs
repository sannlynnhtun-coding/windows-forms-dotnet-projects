using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Circulation.Returns;

public sealed class ReturnsGetLoanDetailsService(IDatabaseConnections connections)
{
    public Result<GetLoanDetailsResponse> GetLoanDetails(GetLoanDetailsRequest request)
    {
        #region Validate input

        if (request.LoanId.IsNullOrEmpty())
            return Result<GetLoanDetailsResponse>.NotFoundError("Record not found.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT br.*,b.*,bw.* FROM tblborrow br JOIN tblbooks b ON br.AccessionNo=b.AccessionNo JOIN tblborrower bw ON br.BorrowerId=bw.BorrowerId WHERE br.BorrowId=@id",
                ("@id", request.LoanId));

            if (table.Rows.Count == 0)
                return Result<GetLoanDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetLoanDetailsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetLoanDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetLoanDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
