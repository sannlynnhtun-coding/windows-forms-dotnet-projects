using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Shared.PlotLookups;

public sealed class PlotLookupsGetPlotChoicesService(IDatabaseConnections connections)
{
    public Result<GetPlotChoicesResponse> GetPlotChoices(GetPlotChoicesRequest request)
    {
        #region Get Plot Choices

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var rows = connection.ReadTable(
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
