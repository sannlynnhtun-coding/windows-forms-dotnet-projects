using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.UpdatePlotSale;

public sealed class UpdatePlotSaleService(IDatabaseConnections connections)
{
    public Result<UpdatePlotSaleResponse> Execute(UpdatePlotSaleRequest request)
    {
        #region Validate input

        if (request.CustomerName.IsNullOrEmpty() || request.PlotNumber.IsNullOrEmpty()
            || request.Installments is null)
            return Result<UpdatePlotSaleResponse>.ValidationError("Select a customer, plot and installment schedule.");

        #endregion

        #region Prepare operation data

        var calculation = PlotRules.Calculate(request.Size, request.Rate, request.Booking, request.Agreement);

        #endregion

        #region Validate input

        if (calculation.IsError)
            return Result<UpdatePlotSaleResponse>.ValidationError(calculation.Message);

        #endregion

        #region Prepare operation data

        var amounts = calculation.Data;

        #endregion

        #region Validate input

        if (request.Installments.Any(x => x.Number <= 0 || x.Amount <= 0)
            || request.Installments.Select(x => x.Number).Distinct().Count() != request.Installments.Count
            || request.Installments.Sum(x => (long)x.Amount) > amounts.Balance)
            return Result<UpdatePlotSaleResponse>.ValidationError("Invalid installment schedule.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var transaction = connection.BeginTransaction();
            int customer;

            using (var find = Sql.Command(
                connection,
                transaction,
                "SELECT CUSTOMERID FROM Customer WHERE CUSTOMERNAME=@name",
                ("@name", request.CustomerName)))
            {
                var value = find.ExecuteScalar();

                if (value is null)
                    return Result<UpdatePlotSaleResponse>.NotFoundError("Customer not found.");

                customer = Convert.ToInt32(value);
            }

            int id = request.Id;

            using (var receipts = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM Receipt WHERE PLOTSELLID=@id",
                ("@id", id)))
                if (Convert.ToInt32(receipts.ExecuteScalar()) > 0)
                    return Result<UpdatePlotSaleResponse>.ValidationError(
                        "This plot has receipts. Reverse those receipts before amending the sale.");

            using (var clear = Sql.Command(
                connection,
                transaction,
                "DELETE FROM Installment WHERE PLOTSELLID=@id",
                ("@id", id)))
                clear.ExecuteNonQuery();

            using (var plot = Sql.Command(
                connection,
                transaction,
                "UPDATE PlotSell SET CUSTOMERID=@CUSTOMERID,CUSTOMERNAME=@CUSTOMERNAME,PLOTNO=@PLOTNO,SURVEYNO=@SURVEYNO,PLOTSIZE=@PLOTSIZE,RATE=@RATE,TOTALAMOUNT=@TOTALAMOUNT,BOOKINGAMOUNT=@BOOKINGAMOUNT,AGREEMENTAMOUNT=@AGREEMENTAMOUNT,TOTALPAIDAMOUNT=@TOTALPAIDAMOUNT,BALANCEAMOUNT=@BALANCEAMOUNT,EXTRADETAIL=@EXTRADETAIL,PLOTSELLDATE=@PLOTSELLDATE WHERE PLOTSELLID=@PLOTSELLID",
                ("@PLOTSELLID", id),
                ("@CUSTOMERID", customer),
                ("@CUSTOMERNAME", request.CustomerName),
                ("@PLOTNO", request.PlotNumber),
                ("@SURVEYNO", request.SurveyNumber),
                ("@PLOTSIZE", amounts.Size),
                ("@RATE", amounts.Rate),
                ("@TOTALAMOUNT", amounts.Total),
                ("@BOOKINGAMOUNT", amounts.Booking),
                ("@AGREEMENTAMOUNT", amounts.Agreement),
                ("@TOTALPAIDAMOUNT", amounts.Paid),
                ("@BALANCEAMOUNT", amounts.Balance),
                ("@EXTRADETAIL", request.Extra),
                ("@PLOTSELLDATE", request.Date)))
                if (plot.ExecuteNonQuery() == 0)
                    return Result<UpdatePlotSaleResponse>.NotFoundError("Plot sale not found.");

            foreach (var installment in request.Installments)
            {
                using var insert = Sql.Command(
                    connection,
                    transaction,
                    "INSERT INTO Installment(INSTALLMENTNO,INSTALLMENTDATE,INSTALLMENT,PLOTSELLID,CUSTOMERID,PAIDSTATUS) VALUES(@number,@date,@amount,@plot,@customer,'UNPAID')",
                    ("@number", installment.Number),
                    ("@date", installment.Date),
                    ("@amount", installment.Amount),
                    ("@plot", id),
                    ("@customer", customer));

                insert.ExecuteNonQuery();
            }

            PlotAccounting.Rebuild(connection, transaction, id);

            transaction.Commit();

            return Result<UpdatePlotSaleResponse>.Success(new(id), "Plot sale saved.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<UpdatePlotSaleResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdatePlotSaleResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
