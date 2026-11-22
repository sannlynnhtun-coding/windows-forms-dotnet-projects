using System;
using System.Data;
using System.Data.Common;

namespace RealEstateManagementSystem.Shared;

internal static class PlotAccounting
{
    internal static void Rebuild(DbConnection connection, DbTransaction transaction, int plot)
    {
        #region Rebuild

        var rows = Sql.Read(
            connection,
            transaction,
            "SELECT PLOTSELLDATE,TOTALAMOUNT,BOOKINGAMOUNT,AGREEMENTAMOUNT FROM PlotSell WHERE PLOTSELLID=@id",
            ("@id", plot));
        var row = rows.Rows[0];
        int total = Convert.ToInt32(row["TOTALAMOUNT"]), booking = Convert.ToInt32(row["BOOKINGAMOUNT"]), agreement = Convert.ToInt32(
            row["AGREEMENTAMOUNT"]), balance = total;
        DateTime date = Convert.ToDateTime(row["PLOTSELLDATE"]);

        using (var clear = Sql.Command(
            connection,
            transaction,
            "DELETE FROM Ledger WHERE PLOTSELLID=@id",
            ("@id", plot)))
            clear.ExecuteNonQuery();

        void Post(DateTime when, string type, int voucher, int debit, int credit)
        {
            #region Apply operation changes

            balance = checked(balance - credit);

            #endregion

            #region Prepare operation data

            using var entry = Sql.Command(
                connection,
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

            #region Apply operation changes

            entry.ExecuteNonQuery();

            #endregion
        }

        Post(date, "TOTAL PLOT SELL AMOUNT", plot, total, 0);

        Post(date, "Booking AMOUNT", plot, 0, booking);

        Post(date, "AGREEMENT AMOUNT", plot, 0, agreement);

        var receipts = Sql.Read(
            connection,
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

        using (var update = Sql.Command(
            connection,
            transaction,
            "UPDATE PlotSell SET TOTALPAIDAMOUNT=@paid,BALANCEAMOUNT=@balance WHERE PLOTSELLID=@plot",
            ("@paid", checked(total - balance)),
            ("@balance", balance),
            ("@plot", plot)))
            update.ExecuteNonQuery();

        var installments = Sql.Read(
            connection,
            transaction,
            "SELECT INSTALLMENTNO,INSTALLMENT FROM Installment WHERE PLOTSELLID=@plot",
            ("@plot", plot));

        foreach (DataRow installment in installments.Rows)
        {
            int number = Convert.ToInt32(installment["INSTALLMENTNO"]), paid = 0;

            foreach (DataRow receipt in receipts.Rows)
                if (Convert.ToInt32(receipt["INSTALLMENTNO"]) == number)
                    paid = checked(paid + Convert.ToInt32(receipt["AMOUNT"]));

            using var status = Sql.Command(
                connection,
                transaction,
                "UPDATE Installment SET PAIDSTATUS=@status WHERE PLOTSELLID=@plot AND INSTALLMENTNO=@number",
                ("@status", paid >= Convert.ToInt32(installment["INSTALLMENT"]) ? "PAID" : "UNPAID"),
                ("@plot", plot),
                ("@number", number));

            status.ExecuteNonQuery();
        }

        #endregion
    }
}
