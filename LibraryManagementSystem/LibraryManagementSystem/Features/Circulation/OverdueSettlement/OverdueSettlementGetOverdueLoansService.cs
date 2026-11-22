using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Circulation.OverdueSettlement;

public sealed class OverdueSettlementGetOverdueLoansService(IDatabaseConnections connections)
{
    public Result<GetOverdueLoansResponse> GetOverdueLoans(GetOverdueLoansRequest request)
    {
        #region Get Overdue Loans

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT br.BorrowerId,BookTitle,DateBorrowed,Purpose,DueDate,BorrowId,br.AccessionNo FROM tblborrow br JOIN tblbooks b ON br.AccessionNo=b.AccessionNo JOIN tblborrower bw ON br.BorrowerId=bw.BorrowerId WHERE br.Status='Borrowed' AND Due=1 AND br.BorrowerId LIKE @search ORDER BY BorrowId DESC",
                ("@search", "%" + (request.Search ?? string.Empty) + "%"));

            return Result<GetOverdueLoansResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetOverdueLoansResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetOverdueLoansResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
