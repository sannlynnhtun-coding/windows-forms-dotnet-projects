using Shared;
using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Catalog.Books;

public sealed class BooksCreateBookService(IDatabaseConnections connections)
{
    public Result<CreateBookResponse> CreateBook(CreateBookRequest request)
    {
        #region Validate input

        if (request.AccessionNo.IsNullOrEmpty() || request.Title.IsNullOrEmpty()
            || request.Description.IsNullOrEmpty()
            || request.Author.IsNullOrEmpty()
            || request.Publisher.IsNullOrEmpty())
            return Result<CreateBookResponse>.ValidationError("All fields are required to be filled up.");

        if (!int.TryParse(request.CategoryId, out int category) || category <= 0)
            return Result<CreateBookResponse>.InvalidDataError("Select a category.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

            if (connection.ExecuteScalar<int>(
                connection.Sql(
                transaction,
                "SELECT COUNT(*) FROM tblcategory WHERE CategoryId=@id",
                ("@id", category))) == 0)
                return Result<CreateBookResponse>.NotFoundError("Category not found.");

            if (connection.ExecuteScalar<int>(
                connection.Sql(
                transaction,
                "SELECT COUNT(*) FROM tblbooks WHERE AccessionNo=@id",
                ("@id", request.AccessionNo))) > 0)
                return Result<CreateBookResponse>.DuplicateRecordError("Accession number is already in use.");

            connection.Execute(
                connection.Sql(
                transaction,
                "INSERT INTO tblbooks (AccessionNo,BookTitle,BookDesc,Author,PublishDate,BookPublisher,CategoryId,BookPrice,BookQuantity,Status,DeweyDecimal,OverAllQty,Donate,Remark,BookType) VALUES (@id,@title,@description,@author,@published,@publisher,@category,0,1,'Available',@dewey,1,0,'Donate',@type)",
                ("@id", request.AccessionNo),
                ("@title", request.Title),
                ("@description", request.Description),
                ("@author", request.Author),
                ("@published", request.Published.Date),
                ("@publisher", request.Publisher),
                ("@category", category),
                ("@dewey", request.DeweyDecimal),
                ("@type", request.BookType)));

            BookCopies.Sync(connection, transaction, request.Title);

            transaction.Commit();

            return Result<CreateBookResponse>.Success(new(request.AccessionNo), "Books has been saved in the database");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<CreateBookResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateBookResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
