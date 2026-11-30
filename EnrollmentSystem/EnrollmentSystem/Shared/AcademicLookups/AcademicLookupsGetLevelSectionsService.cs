using Shared;
using System;
using System.Data;
using System.Linq;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Shared.AcademicLookups;

public sealed class AcademicLookupsGetLevelSectionsService(IDatabaseConnections connections)
{
    public Result<GetLevelSectionsResponse> GetLevelSections(GetLevelSectionsRequest request)
    {
        #region Get Level Sections

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT SECTION FROM tblsection WHERE LEVEL=@level",
                ("@level", request.Level));

            return Result<GetLevelSectionsResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetLevelSectionsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetLevelSectionsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
