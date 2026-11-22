using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.UpdatePlotReceipt;

public sealed class UpdatePlotReceiptService(IDatabaseConnections connections)
{
    public Result<UpdatePlotReceiptResponse> Execute(UpdatePlotReceiptRequest request)
    {
        #region Validate input

        if (request.PlotId <= 0 || request.InstallmentNumber <= 0 || !int.TryParse(request.Amount, out int amount)
            || amount <= 0)
            return Result<UpdatePlotReceiptResponse>.ValidationError(
                "Select a plot, installment and positive whole payment.");

        if (request.PaymentMode is not ("Cash" or "Cheque"))
            return Result<UpdatePlotReceiptResponse>.ValidationError("Choose Cash or Cheque.");

        if (request.PaymentMode == "Cheque" && request.ChequeNumber.IsNullOrEmpty())
            return Result<UpdatePlotReceiptResponse>.ValidationError("Enter a cheque number.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var transaction = connection.BeginTransaction();
            int id = request.Id;

            using (var original = Sql.Command(
                connection,
                transaction,
                "SELECT PLOTSELLID FROM Receipt WHERE RECEIPTID=@id",
                ("@id", id)))
            {
                var value = original.ExecuteScalar();

                if (value is null)
                    return Result<UpdatePlotReceiptResponse>.NotFoundError("Receipt not found.");

                if (Convert.ToInt32(value) != request.PlotId)
                    return Result<UpdatePlotReceiptResponse>.ValidationError(
                        "A receipt cannot be moved to another plot.");
            }

            var plots = Sql.Read(
                connection,
                transaction,
                "SELECT CUSTOMERID,CUSTOMERNAME,TOTALAMOUNT,BOOKINGAMOUNT,AGREEMENTAMOUNT FROM PlotSell WHERE PLOTSELLID=@plot",
                ("@plot", request.PlotId));

            if (plots.Rows.Count == 0)
                return Result<UpdatePlotReceiptResponse>.NotFoundError("Plot sale not found.");

            var plot = plots.Rows[0];
            var schedules = Sql.Read(
                connection,
                transaction,
                "SELECT INSTALLMENTDATE,INSTALLMENT FROM Installment WHERE PLOTSELLID=@plot AND INSTALLMENTNO=@number",
                ("@plot", request.PlotId),
                ("@number", request.InstallmentNumber));

            if (schedules.Rows.Count == 0)
                return Result<UpdatePlotReceiptResponse>.NotFoundError("Installment not found.");

            int installmentPaid, totalPaid;

            using (var sum = Sql.Command(
                connection,
                transaction,
                "SELECT SUM(AMOUNT) FROM Receipt WHERE PLOTSELLID=@plot AND INSTALLMENTNO=@number AND RECEIPTID<>@id",
                ("@plot", request.PlotId),
                ("@number", request.InstallmentNumber),
                ("@id", id)))
            {
                var value = sum.ExecuteScalar();

                installmentPaid = value is null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
            }

            using (var sum = Sql.Command(
                connection,
                transaction,
                "SELECT SUM(AMOUNT) FROM Receipt WHERE PLOTSELLID=@plot AND RECEIPTID<>@id",
                ("@plot", request.PlotId),
                ("@id", id)))
            {
                var value = sum.ExecuteScalar();

                totalPaid = value is null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
            }

            long remaining = (long)Convert.ToInt32(plot["TOTALAMOUNT"]) - Convert.ToInt32(plot["BOOKINGAMOUNT"]) - Convert.ToInt32(
                plot["AGREEMENTAMOUNT"]) - totalPaid;

            if (amount > (long)Convert.ToInt32(schedules.Rows[0]["INSTALLMENT"]) - installmentPaid || amount > remaining)
                return Result<UpdatePlotReceiptResponse>.ValidationError(
                    "Payment exceeds the installment or plot balance.");

            using (var receipt = Sql.Command(
                connection,
                transaction,
                "UPDATE Receipt SET RECEIPTDATE=@RECEIPTDATE,CUSTOMERID=@CUSTOMERID,CUSTOMERNAME=@CUSTOMERNAME,PAYMENTMODE=@PAYMENTMODE,CHEQUEDATE=@CHEQUEDATE,CHEQUENO=@CHEQUENO,INSTALLMENTNO=@INSTALLMENTNO,INSTALLMENTDATE=@INSTALLMENTDATE,AMOUNT=@AMOUNT,EXTRADETAIL=@EXTRADETAIL,PLOTSELLID=@PLOTSELLID WHERE RECEIPTID=@RECEIPTID",
                ("@RECEIPTID", id),
                ("@RECEIPTDATE", request.Date),
                ("@CUSTOMERID", plot["CUSTOMERID"]),
                ("@CUSTOMERNAME", plot["CUSTOMERNAME"]),
                ("@PAYMENTMODE", request.PaymentMode),
                ("@CHEQUEDATE", request.ChequeDate),
                ("@CHEQUENO", request.ChequeNumber),
                ("@INSTALLMENTNO", request.InstallmentNumber),
                ("@INSTALLMENTDATE", schedules.Rows[0]["INSTALLMENTDATE"]),
                ("@AMOUNT", amount),
                ("@EXTRADETAIL", request.Extra),
                ("@PLOTSELLID", request.PlotId)))
                receipt.ExecuteNonQuery();

            PlotAccounting.Rebuild(connection, transaction, request.PlotId);

            transaction.Commit();

            return Result<UpdatePlotReceiptResponse>.Success(new(id), "Receipt saved.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<UpdatePlotReceiptResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdatePlotReceiptResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
