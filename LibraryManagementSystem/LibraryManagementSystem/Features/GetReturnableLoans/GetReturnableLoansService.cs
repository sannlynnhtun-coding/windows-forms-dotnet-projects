using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.GetReturnableLoans;

public sealed class GetReturnableLoansService(IDatabaseConnections connections)
{
    public Result<GetReturnableLoansResponse> Execute(GetReturnableLoansRequest request)
    {
        #region Get Returnable Loans

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT br.BorrowerId,BookTitle,DateBorrowed,Purpose,DueDate,BorrowId,br.AccessionNo FROM tblborrow br JOIN tblbooks b ON br.AccessionNo=b.AccessionNo JOIN tblborrower bw ON br.BorrowerId=bw.BorrowerId WHERE br.Status='Borrowed' AND Due=0 AND br.BorrowerId LIKE @search ORDER BY BorrowId DESC",
                ("@search", "%" + (request.Search ?? string.Empty) + "%"));

            return Result<GetReturnableLoansResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetReturnableLoansResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetReturnableLoansResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
