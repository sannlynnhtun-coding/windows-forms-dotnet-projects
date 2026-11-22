using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.GetLeaves;

public sealed class GetLeavesService(IDatabaseConnections connections)
{
    public Result<GetLeavesResponse> Execute(GetLeavesRequest request)
    {
        #region Get Leaves

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT  Leave_Details.Leave_Id , Emp_Details.Full_Name , Leave_Details.App_Date,Leave_Details.Res_Date, Leave_Details.Type FROM  Leave_Details INNER JOIN Emp_Details ON Leave_Details.Emp_Id = Emp_Details.Emp_Id");

            return Result<GetLeavesResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetLeavesResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetLeavesResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
