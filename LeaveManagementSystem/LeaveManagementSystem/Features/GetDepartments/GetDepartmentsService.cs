using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.GetDepartments;

public sealed class GetDepartmentsService(IDatabaseConnections connections)
{
    public Result<GetDepartmentsResponse> Execute(GetDepartmentsRequest request)
    {
        #region Get Departments

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(connection, "SELECT ID,DEPARTMENT FROM tbldepartment");

            return Result<GetDepartmentsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
