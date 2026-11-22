using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Shared.AcademicLookups;

public sealed class AcademicLookupsGetAcademicYearsService(IDatabaseConnections connections)
{
    public Result<GetAcademicYearsResponse> GetAcademicYears(GetAcademicYearsRequest request)
    {
        #region Get Academic Years

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT AY_ID AS ID,ACADYR AS 'School Year' FROM ay WHERE ACADYR LIKE @search",
                ("@search", "%" + request.Search + "%"));

            return Result<GetAcademicYearsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetAcademicYearsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetAcademicYearsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
