using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.JobHistory;

public sealed class JobHistoryGetJobHistoryService(IDatabaseConnections connections)
{
    public Result<GetJobHistoryResponse> GetJobHistory(GetJobHistoryRequest request)
    {
        #region Get Job History

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT Emp_Details.Full_Name, Job_HSDetails.Jh_ID, Job_HSDetails.Jh_Joingdate, Job_HSDetails.jh_Resigndate, Job_HSDetails.jh_Jobtitle FROM  Job_HSDetails INNER JOIN  Emp_Details ON Job_HSDetails.Jh_EmpID = Emp_Details.Emp_Id");

            return Result<GetJobHistoryResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetJobHistoryResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetJobHistoryResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
