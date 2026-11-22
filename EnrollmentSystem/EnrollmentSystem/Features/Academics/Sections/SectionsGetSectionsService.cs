using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Academics.Sections;

public sealed class SectionsGetSectionsService(IDatabaseConnections connections)
{
    public Result<GetSectionsResponse> GetSections(GetSectionsRequest request)
    {
        #region Get Sections

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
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
