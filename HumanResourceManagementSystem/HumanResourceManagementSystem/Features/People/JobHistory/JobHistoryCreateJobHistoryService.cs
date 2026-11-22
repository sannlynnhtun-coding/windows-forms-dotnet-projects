using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.JobHistory;

public sealed class JobHistoryCreateJobHistoryService(IDatabaseConnections connections)
{
    public Result<CreateJobHistoryResponse> CreateJobHistory(CreateJobHistoryRequest request)
    {
        #region Validate input

        if (request.JBHID.IsNullOrEmpty() || request.JBEMPID.IsNullOrEmpty())
            return Result<CreateJobHistoryResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "INSERT INTO Job_HSDetails VALUES(@value0,@value1,@value2,@value3,@value4,@value5)",
                ("@value0", request.JBHID),
                ("@value1", request.JBEMPID),
                ("@value2", request.JBJOINGDATE),
                ("@value3", request.JBRSGDATE),
                ("@value4", request.JBTITLE),
                ("@value5", request.COMMENT),
                ("@jbhid", request.JBHID),
                ("@jbempid", request.JBEMPID),
                ("@jbjoingdate", request.JBJOINGDATE),
                ("@jbrsgdate", request.JBRSGDATE),
                ("@jbtitle", request.JBTITLE),
                ("@jbcomment", request.COMMENT));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<CreateJobHistoryResponse>.NotFoundError("Record not found.");

            return Result<CreateJobHistoryResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<CreateJobHistoryResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateJobHistoryResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
