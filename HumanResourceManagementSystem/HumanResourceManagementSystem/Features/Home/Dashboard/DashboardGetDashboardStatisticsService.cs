using Shared;
using System;
using System.Data;
using System.Linq;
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

                var command = connection.Sql(null, query);

                #endregion

                #region Return operation result

                return Convert.ToInt32(connection.ExecuteScalar(command));

                #endregion
            }

            return Result<GetDashboardStatisticsResponse>.Success(
                new(
                Count("SELECT COUNT(*) FROM Dep_Details WHERE Dep_Status='A'"),
                Count("SELECT COUNT(*) FROM Emp_Details WHERE Sex='Male' OR Sex='Female'"),
                Count("SELECT COUNT(*) FROM Emp_Details WHERE Sex='Male'"),
                Count("SELECT COUNT(*) FROM Emp_Details WHERE Sex='Female'"),
                Count(
                    "SELECT COUNT(*) FROM Att_Details WHERE Status='IN' AND Date_Time>=date('now','localtime')"),
                Count("SELECT COUNT(*) FROM Leave_Details WHERE App_Date>=date('now','localtime')")));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
