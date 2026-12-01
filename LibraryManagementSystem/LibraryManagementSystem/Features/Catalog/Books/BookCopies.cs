using LibraryManagementSystem.Shared;
using Shared;
using System;
using System.Data.Common;

namespace LibraryManagementSystem.Features.Catalog.Books;

internal static class BookCopies
{
    internal static void Sync(DbConnection connection, DbTransaction transaction, string title)
    {
        #region Prepare count

        int count;

        #endregion

        #region Configure count

        count = connection.ExecuteScalar<int>(
            connection.Sql(
            transaction,
            "SELECT COUNT(*) FROM tblbooks WHERE BookTitle=@title",
            ("@title", title)));

        #endregion

        #region Process conditional steps

        if (count == 0)
        {
            var remove = connection.Sql(
                transaction,
                "DELETE FROM tblbooknumber WHERE BOOKTITLE=@title",
                ("@title", title));

            connection.Execute(remove);

            return;
        }

        #endregion

        #region Prepare description and author and publisher

        string description, author, publisher;
        DateTime published;

        #endregion

        #region Apply operation changes

        using (var reader = connection.ExecuteReader(
            connection.Sql(
            transaction,
            "SELECT BookDesc,Author,PublishDate,BookPublisher FROM tblbooks WHERE BookTitle=@title ORDER BY BookID LIMIT 1",
            ("@title", title))))
        {
            reader.Read();

            description = Convert.ToString(reader[0]);

            author = Convert.ToString(reader[1]);

            published = Convert.ToDateTime(reader[2]);

            publisher = Convert.ToString(reader[3]);
        }

        #endregion

        #region Prepare exists

        int exists;

        #endregion

        #region Configure exists

        exists = connection.ExecuteScalar<int>(
            connection.Sql(
            transaction,
            "SELECT COUNT(*) FROM tblbooknumber WHERE BOOKTITLE=@title",
            ("@title", title)));

        #endregion

        #region Prepare query

        string query = exists > 0 ? "UPDATE tblbooknumber SET QTY=@quantity,`Desc`=@description,Author=@author,PublishDate=@published,Publisher=@publisher WHERE BOOKTITLE=@title" : "INSERT INTO tblbooknumber (BOOKTITLE,QTY,`Desc`,Author,PublishDate,Publisher) VALUES (@title,@quantity,@description,@author,@published,@publisher)";
        var write = connection.Sql(
            transaction,
            query,
            ("@title", title),
            ("@quantity", count),
            ("@description", description),
            ("@author", author),
            ("@published", published),
            ("@publisher", publisher));

        #endregion

        #region Execute non query

        connection.Execute(write);

        #endregion
    }
}
