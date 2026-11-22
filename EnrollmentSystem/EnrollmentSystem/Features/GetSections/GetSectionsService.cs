using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.GetSections;

public sealed class GetSectionsService(IDatabaseConnections connections)
{
    public Result<GetSectionsResponse> Execute(GetSectionsRequest request)
    {
        #region Get Sections

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT SECTIONID AS ID,SECTION,LEVEL FROM tblsection WHERE SECTION LIKE @search",
                ("@search", "%" + request.Search + "%"));

            return Result<GetSectionsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetSectionsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetSectionsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
