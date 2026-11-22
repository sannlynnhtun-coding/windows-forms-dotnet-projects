using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.GetLevels;

public sealed class GetLevelsService(IDatabaseConnections connections)
{
    public Result<GetLevelsResponse> Execute(GetLevelsRequest request)
    {
        #region Get Levels

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT YR_ID AS ID,LEVEL FROM level WHERE LEVEL LIKE @search",
                ("@search", "%" + request.Search + "%"));

            return Result<GetLevelsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetLevelsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetLevelsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
