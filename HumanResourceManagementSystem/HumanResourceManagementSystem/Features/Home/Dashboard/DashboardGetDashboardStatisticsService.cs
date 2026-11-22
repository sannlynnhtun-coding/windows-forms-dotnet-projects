using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Home.Dashboard;

public sealed class DashboardGetDashboardStatisticsService(IDatabaseConnections connections)
{
    public Result<GetDashboardStatisticsResponse> GetDashboardStatistics(GetDashboardStatisticsRequest request)
    {
        #region Execute

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            int Count(string query)
            {
                #region Prepare command

                using var command = connection.CreateSqlCommand(null, query);

                #endregion

                #region Return operation result

                return Convert.ToInt32(command.ExecuteScalar());

                #endregion
            }

            return Result<GetDashboardStatisticsResponse>.Success(
                new(
                Count("SELECT COUNT(*) FROM Dep_Details WHERE Dep_Status='A'"),
                Count("SELECT COUNT(*) FROM Emp_Details WHERE Sex='Male' OR Sex='Female'"),
                Count("SELECT COUNT(*) FROM Emp_Details WHERE Sex='Male'"),
                Count("SELECT COUNT(*) FROM Emp_Details WHERE Sex='Female'"),
                Count(
                    "SELECT COUNT(*) FROM Att_Details WHERE Status='IN' AND Date_Time>=CONVERT(CHAR(8),GETDATE(),112)"),
                Count("SELECT COUNT(*) FROM Leave_Details WHERE App_Date>=CONVERT(CHAR(8),GETDATE(),112)")));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetDashboardStatisticsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetDashboardStatisticsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
