using Shared;
using System;
using System.Data;
using System.Linq;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Shared.EmploymentLookups;

public sealed class EmploymentLookupsGetDepartmentsService(IDatabaseConnections connections)
{
    public Result<GetDepartmentsResponse> GetDepartments(GetDepartmentsRequest request)
    {
        #region Get Departments

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable("SELECT ID,DEPARTMENT FROM tbldepartment");

            return Result<GetDepartmentsResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode is 1555 or 2067)
        {
            return Result<GetDepartmentsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetDepartmentsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
