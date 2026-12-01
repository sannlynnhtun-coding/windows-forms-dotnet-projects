using Shared;
using System;
using System.Data;
using System.Data.Common;

namespace RealEstateManagementSystem.Shared;

internal static class PlotAccounting
{
    internal static void Rebuild(DbConnection connection, DbTransaction transaction, int plot)
    {
        #region Rebuild

        var rows = connection.ReadTable(
            transaction,
            "SELECT PLOTSELLDATE,TOTALAMOUNT,BOOKINGAMOUNT,AGREEMENTAMOUNT FROM PlotSell WHERE PLOTSELLID=@id",
            ("@id", plot));
        var row = rows.Rows[0];
        int total = Convert.ToInt32(row["TOTALAMOUNT"]), booking = Convert.ToInt32(row["BOOKINGAMOUNT"]), agreement = Convert.ToInt32(
            row["AGREEMENTAMOUNT"]), balance = total;
        DateTime date = Convert.ToDateTime(row["PLOTSELLDATE"]);

        connection.Execute(
            connection.Sql(
            transaction,
            "DELETE FROM Ledger WHERE PLOTSELLID=@id",
            ("@id", plot)));

        void Post(DateTime when, string type, int voucher, int debit, int credit)
        {
            #region Configure balance

            balance = checked(balance - credit);

            #endregion

            #region Prepare entry

            var entry = connection.Sql(
                transaction,
                "INSERT INTO Ledger(PLOTSELLID,VOUCHERDATE,VOUCHERTYPE,VOUCHERNO,DEBIT,CREDIT,BAL) VALUES(@plot,@date,@type,@voucher,@debit,@credit,@balance)",
                ("@plot", plot),
                ("@date", when.ToString("yyyy-MM-dd")),
                ("@type", type),
                ("@voucher", voucher),
                ("@debit", debit),
                ("@credit", credit),
                ("@balance", balance));

            #endregion

            #region Execute non query

            connection.Execute(entry);

            #endregion
        }

        Post(date, "TOTAL PLOT SELL AMOUNT", plot, total, 0);

        Post(date, "Booking AMOUNT", plot, 0, booking);

        Post(date, "AGREEMENT AMOUNT", plot, 0, agreement);

        var receipts = connection.ReadTable(
            transaction,
            "SELECT RECEIPTID,RECEIPTDATE,INSTALLMENTNO,AMOUNT FROM Receipt WHERE PLOTSELLID=@plot ORDER BY RECEIPTDATE,RECEIPTID",
            ("@plot", plot));

        foreach (DataRow receipt in receipts.Rows)
            Post(
                Convert.ToDateTime(receipt["RECEIPTDATE"]),
                "RECEIPT OF INSTALLMENT NO:" + receipt["INSTALLMENTNO"],
                Convert.ToInt32(receipt["RECEIPTID"]),
                0,
                Convert.ToInt32(receipt["AMOUNT"]));

        connection.Execute(
            connection.Sql(
            transaction,
            "UPDATE PlotSell SET TOTALPAIDAMOUNT=@paid,BALANCEAMOUNT=@balance WHERE PLOTSELLID=@plot",
            ("@paid", checked(total - balance)),
            ("@balance", balance),
            ("@plot", plot)));

        var installments = connection.ReadTable(
            transaction,
            "SELECT INSTALLMENTNO,INSTALLMENT FROM Installment WHERE PLOTSELLID=@plot",
            ("@plot", plot));

        foreach (DataRow installment in installments.Rows)
        {
            int number = Convert.ToInt32(installment["INSTALLMENTNO"]), paid = 0;

            foreach (DataRow receipt in receipts.Rows)
                if (Convert.ToInt32(receipt["INSTALLMENTNO"]) == number)
                    paid = checked(paid + Convert.ToInt32(receipt["AMOUNT"]));

            var status = connection.Sql(
                transaction,
                "UPDATE Installment SET PAIDSTATUS=@status WHERE PLOTSELLID=@plot AND INSTALLMENTNO=@number",
                ("@status", paid >= Convert.ToInt32(installment["INSTALLMENT"]) ? "PAID" : "UNPAID"),
                ("@plot", plot),
                ("@number", number));

            connection.Execute(status);
        }

        #endregion
    }
}
