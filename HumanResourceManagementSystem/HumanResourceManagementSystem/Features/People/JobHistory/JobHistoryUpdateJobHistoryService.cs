using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.JobHistory;

public sealed class JobHistoryUpdateJobHistoryService(IDatabaseConnections connections)
{
    public Result<UpdateJobHistoryResponse> UpdateJobHistory(UpdateJobHistoryRequest request)
    {
        #region Validate input

        if (request.JBHID.IsNullOrEmpty() || request.JBEMPID.IsNullOrEmpty())
            return Result<UpdateJobHistoryResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "UPDATE Job_HSDetails SET Jh_Joingdate=@value0,jh_Resigndate=@value1,jh_Jobtitle=@value2,jh_comment= @value3 WHERE (Jh_ID = @value4)",
                ("@value0", request.JBJOINGDATE),
                ("@value1", request.JBRSGDATE),
                ("@value2", request.JBTITLE),
                ("@value3", request.COMMENT),
                ("@value4", request.JBHID),
                ("@jbhid", request.JBHID),
                ("@jbempid", request.JBEMPID),
                ("@jbjoingdate", request.JBJOINGDATE),
                ("@jbrsgdate", request.JBRSGDATE),
                ("@jbtitle", request.JBTITLE),
                ("@comment", request.COMMENT));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<UpdateJobHistoryResponse>.NotFoundError("Record not found.");

            return Result<UpdateJobHistoryResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<UpdateJobHistoryResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateJobHistoryResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
