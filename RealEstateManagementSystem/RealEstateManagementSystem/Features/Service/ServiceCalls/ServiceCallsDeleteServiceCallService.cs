using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Service.ServiceCalls;

public sealed class ServiceCallsDeleteServiceCallService(IDatabaseConnections connections)
{
    public Result<DeleteServiceCallResponse> DeleteServiceCall(DeleteServiceCallRequest request)
    {
        #region Validate input

        if (request.Id <= 0)
            return Result<DeleteServiceCallResponse>.InvalidDataError("Select a call.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var delete = connection.Sql(
                null,
                "DELETE FROM CallRecorder WHERE CALLID=@id",
                ("@id", request.Id));

            if (connection.Execute(delete) == 0)
                return Result<DeleteServiceCallResponse>.NotFoundError("Call not found.");

            return Result<DeleteServiceCallResponse>.Success(new(), "Call deleted.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<DeleteServiceCallResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteServiceCallResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
