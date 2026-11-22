using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.People.Borrowers;

public sealed class BorrowersGetBorrowersService(IDatabaseConnections connections)
{
    public Result<GetBorrowersResponse> GetBorrowers(GetBorrowersRequest request)
    {
        #region Get Borrowers

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT BorrowerId,Firstname,Lastname,MiddleName,Address,Sex,ContactNo,CourseYear AS 'Course/Year' FROM tblborrower WHERE Stats='Active' ORDER BY IDNO");

            return Result<GetBorrowersResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetBorrowersResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetBorrowersResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
