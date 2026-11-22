using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Service.ServiceCalls;

public sealed class ServiceCallsGetNextServiceCallNumberService(IDatabaseConnections connections)
{
    public Result<GetNextServiceCallNumberResponse> GetNextServiceCallNumber(GetNextServiceCallNumberRequest request)
    {
        #region Get Next Call Number

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            return Result<GetNextServiceCallNumberResponse>.Success(
                new(
                connection.NextRecordNumber(
                null,
                "CallRecorder",
                "CALLID")));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetNextServiceCallNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextServiceCallNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
