using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.GetCategories;

public sealed class GetCategoriesService(IDatabaseConnections connections)
{
    public Result<GetCategoriesResponse> Execute(GetCategoriesRequest request)
    {
        #region Get Categories

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT CategoryId,Category,DDecimal AS DeweyDecimal FROM tblcategory WHERE Category!='ALL' ORDER BY Category");

            return Result<GetCategoriesResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetCategoriesResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetCategoriesResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
