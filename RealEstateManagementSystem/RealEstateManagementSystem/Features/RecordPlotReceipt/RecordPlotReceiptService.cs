using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.RecordPlotReceipt;

public sealed class RecordPlotReceiptService(IDatabaseConnections connections)
{
    public Result<RecordPlotReceiptResponse> Execute(RecordPlotReceiptRequest request)
    {
        #region Validate input

        if (request.PlotId <= 0 || request.InstallmentNumber <= 0 || !int.TryParse(request.Amount, out int amount)
            || amount <= 0)
            return Result<RecordPlotReceiptResponse>.ValidationError(
                "Select a plot, installment and positive whole payment.");

        if (request.PaymentMode is not ("Cash" or "Cheque"))
            return Result<RecordPlotReceiptResponse>.ValidationError("Choose Cash or Cheque.");

        if (request.PaymentMode == "Cheque" && request.ChequeNumber.IsNullOrEmpty())
            return Result<RecordPlotReceiptResponse>.ValidationError("Enter a cheque number.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            using var transaction = connection.BeginTransaction();
            int id = RecordNumbers.Next(connection, transaction, "Receipt", "RECEIPTID");
            var plots = Sql.Read(
                connection,
                transaction,
                "SELECT CUSTOMERID,CUSTOMERNAME,TOTALAMOUNT,BOOKINGAMOUNT,AGREEMENTAMOUNT FROM PlotSell WHERE PLOTSELLID=@plot",
                ("@plot", request.PlotId));

            if (plots.Rows.Count == 0)
                return Result<RecordPlotReceiptResponse>.NotFoundError("Plot sale not found.");

            var plot = plots.Rows[0];
            var schedules = Sql.Read(
                connection,
                transaction,
                "SELECT INSTALLMENTDATE,INSTALLMENT FROM Installment WHERE PLOTSELLID=@plot AND INSTALLMENTNO=@number",
                ("@plot", request.PlotId),
                ("@number", request.InstallmentNumber));

            if (schedules.Rows.Count == 0)
                return Result<RecordPlotReceiptResponse>.NotFoundError("Installment not found.");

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
                return Result<RecordPlotReceiptResponse>.ValidationError(
                    "Payment exceeds the installment or plot balance.");

            using (var receipt = Sql.Command(
                connection,
                transaction,
                "INSERT INTO Receipt(RECEIPTID,RECEIPTDATE,CUSTOMERID,CUSTOMERNAME,PAYMENTMODE,CHEQUEDATE,CHEQUENO,INSTALLMENTNO,INSTALLMENTDATE,AMOUNT,EXTRADETAIL,PLOTSELLID) VALUES(@RECEIPTID,@RECEIPTDATE,@CUSTOMERID,@CUSTOMERNAME,@PAYMENTMODE,@CHEQUEDATE,@CHEQUENO,@INSTALLMENTNO,@INSTALLMENTDATE,@AMOUNT,@EXTRADETAIL,@PLOTSELLID)",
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

            return Result<RecordPlotReceiptResponse>.Success(new(id), "Receipt saved.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<RecordPlotReceiptResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<RecordPlotReceiptResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
