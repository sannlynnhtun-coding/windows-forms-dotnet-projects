using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.SettleOverdueLoan;

public sealed class SettleOverdueLoanService(IDatabaseConnections connections)
{
    public Result<SettleOverdueLoanResponse> Execute(SettleOverdueLoanRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.LoanId, out int id) || id <= 0)
            return Result<SettleOverdueLoanResponse>.InvalidDataError("Select a loan.");

        if (request.Tendered.IsNullOrEmpty())
            return Result<SettleOverdueLoanResponse>.ValidationError("Enter a tendered amount.");

        #endregion

        #region Prepare operation data

        var input = LoanRules.Fee("0", request.Interval, request.Rate, request.Tendered);

        #endregion

        #region Check operation result

        if (!input.IsSuccess)
            return Result<SettleOverdueLoanResponse>.ValidationError(input.Message);

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            string accession, borrower, status;
            TimeSpan duration;

            using (var command = Sql.Command(
                connection,
                transaction,
                "SELECT AccessionNo,BorrowerId,Status,TIMEDIFF(NOW(),DueDate) FROM tblborrow WHERE BorrowId=@id FOR UPDATE",
                ("@id", id)))
            using (var reader = command.ExecuteReader())
            {
                if (!reader.Read())
                    return Result<SettleOverdueLoanResponse>.NotFoundError("Loan not found.");

                accession = Convert.ToString(reader[0]);

                borrower = Convert.ToString(reader[1]);

                status = Convert.ToString(reader[2]);

                duration = (TimeSpan)reader[3];
            }

            if (status != "Borrowed")
                return Result<SettleOverdueLoanResponse>.DuplicateRecordError("This book was already returned.");

            var fee = LoanRules.Fee(
                Math.Max(0, (int)duration.TotalHours).ToString(),
                request.Interval,
                request.Rate,
                request.Tendered);

            if (!fee.IsSuccess)
                return Result<SettleOverdueLoanResponse>.ValidationError(fee.Message);

            if (fee.Data.Change < 0)
                return Result<SettleOverdueLoanResponse>.ValidationError(
                    "The tendered amount is less than the total payments.",
                    new(
                        fee.Data.Total,
                        fee.Data.Change));

            using (var command = Sql.Command(
                connection,
                transaction,
                "INSERT INTO tblpayment (BorrowId,Payment,`Change`,DatePayed,BorrowerId,Remarks) VALUES (@id,@total,@change,NOW(),@borrower,'Settled')",
                ("@id", id),
                ("@total", fee.Data.Total),
                ("@change", fee.Data.Change),
                ("@borrower", borrower)))
                command.ExecuteNonQuery();

            using (var command = Sql.Command(
                connection,
                transaction,
                "INSERT INTO tblreturn (BorrowId,NoCopies,DateReturned,Remarks) VALUES (@id,1,NOW(),'Returned')",
                ("@id", id)))
                command.ExecuteNonQuery();

            using (var command = Sql.Command(
                connection,
                transaction,
                "UPDATE tblbooks SET Status='Available' WHERE AccessionNo=@id",
                ("@id", accession)))
                command.ExecuteNonQuery();

            using (var command = Sql.Command(
                connection,
                transaction,
                "UPDATE tblborrow SET Status='Returned',Due=0 WHERE BorrowId=@id",
                ("@id", id)))
                command.ExecuteNonQuery();

            transaction.Commit();

            return Result<SettleOverdueLoanResponse>.Success(
                new(fee.Data.Total, fee.Data.Change),
                "Book has been returned and settled in the library");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<SettleOverdueLoanResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<SettleOverdueLoanResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
