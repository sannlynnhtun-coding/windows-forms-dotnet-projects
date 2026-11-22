using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.DeleteProductCompany;

public sealed class DeleteProductCompanyService(IDatabaseConnections connections)
{
    public Result<DeleteProductCompanyResponse> Execute(DeleteProductCompanyRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.PRODUCTCOMPANYID, out var valuePRODUCTCOMPANYID))
            return Result<DeleteProductCompanyResponse>.ValidationError("Enter a valid productcompanyid.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "DELETE FROM ProductCompany WHERE PRODUCTCOMPANYID=@PRODUCTCOMPANYID",
                ("@PRODUCTCOMPANYID", valuePRODUCTCOMPANYID));

            if (command.ExecuteNonQuery() == 0)
                return Result<DeleteProductCompanyResponse>.NotFoundError("Record not found.");

            return Result<DeleteProductCompanyResponse>.Success(new(), "Saved successfully.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<DeleteProductCompanyResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteProductCompanyResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
