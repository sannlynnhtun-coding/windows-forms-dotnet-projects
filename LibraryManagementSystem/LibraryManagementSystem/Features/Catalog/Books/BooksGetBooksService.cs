using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Catalog.Books;

public sealed class BooksGetBooksService(IDatabaseConnections connections)
{
    public Result<GetBooksResponse> GetBooks(GetBooksRequest request)
    {
        #region Get Books

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT AccessionNo,BookTitle,BookDesc AS Description,Author,PublishDate,BookPublisher,Category,BookType AS TypeOfBooks,BookPrice AS Price,DeweyDecimal,Remark,Status FROM tblbooks b JOIN tblcategory c ON b.CategoryId=c.CategoryId WHERE BookTitle LIKE @search OR Author LIKE @search OR AccessionNo LIKE @search",
                ("@search", "%" + (request.Search ?? string.Empty) + "%"));

            return Result<GetBooksResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetBooksResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetBooksResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
