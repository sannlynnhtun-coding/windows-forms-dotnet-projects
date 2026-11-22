using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.GetPlotChoices;

public sealed class GetPlotChoicesService(IDatabaseConnections connections)
{
    public Result<GetPlotChoicesResponse> Execute(GetPlotChoicesRequest request)
    {
        #region Get Plot Choices

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = Sql.Read(
                connection,
                "SELECT PLOTSELLID,PLOTNO,SURVEYNO FROM PlotSell WHERE CUSTOMERID=@customer",
                ("@customer", request.CustomerId));

            return Result<GetPlotChoicesResponse>.Success(new(rows));
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<GetPlotChoicesResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetPlotChoicesResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
