using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.JobHistory;

public sealed class JobHistoryDeleteJobHistoryService(IDatabaseConnections connections)
{
    public Result<DeleteJobHistoryResponse> DeleteJobHistory(DeleteJobHistoryRequest request)
    {
        #region Validate input

        if (request.JBEMPID.IsNullOrEmpty())
            return Result<DeleteJobHistoryResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "DELETE FROM Job_HSDetails  WHERE (jh_EmpID = @value0)",
                ("@value0", request.JBEMPID),
                ("@jbheid", request.JBEMPID));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<DeleteJobHistoryResponse>.NotFoundError("Record not found.");

            return Result<DeleteJobHistoryResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<DeleteJobHistoryResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteJobHistoryResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
