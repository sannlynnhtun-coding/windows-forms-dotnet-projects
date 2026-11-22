using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.JobHistory;

public sealed class JobHistoryGetJobHistoryDetailsService(IDatabaseConnections connections)
{
    public Result<GetJobHistoryDetailsResponse> GetJobHistoryDetails(GetJobHistoryDetailsRequest request)
    {
        #region Get Job History Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT Emp_Details.Full_Name,Emp_Details.Emp_Id, Job_HSDetails.Jh_ID,* FROM Job_HSDetails  INNER JOIN Emp_Details  ON Emp_Details.Emp_Id = Job_HSDetails.Jh_EmpID WHERE Job_HSDetails.Jh_EmpID = @value0",
                ("@value0", request.Search));

            if (table.Rows.Count == 0)
                return Result<GetJobHistoryDetailsResponse>.NotFoundError("No matching record.");

            return Result<GetJobHistoryDetailsResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetJobHistoryDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetJobHistoryDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
