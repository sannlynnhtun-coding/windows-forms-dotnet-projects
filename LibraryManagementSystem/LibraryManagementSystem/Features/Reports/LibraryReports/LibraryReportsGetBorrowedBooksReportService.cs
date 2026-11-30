using Shared;
using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Reports.LibraryReports;

public sealed class LibraryReportsGetBorrowedBooksReportService(IDatabaseConnections connections)
{
    public Result<GetBorrowedBooksReportResponse> GetBorrowedBooksReport(GetBorrowedBooksReportRequest request)
    {
        #region Validate input

        if (request.Period is not ("Daily" or "Weekly" or "Monthly" or "DateRange"))
            return Result<GetBorrowedBooksReportResponse>.InvalidDataError("Select a report period.");

        if (request.Period == "DateRange" && request.End.Date < request.Start.Date)
            return Result<GetBorrowedBooksReportResponse>.ValidationError("End date must not be before start date.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            string query = request.Period switch
            {
                "Daily" => "SELECT br.`AccessionNo`, `BookTitle`, `BookDesc` as 'Description',(`Firstname` || ' ' || `Lastname`) as 'Borrower',`NoCopies`, `DateBorrowed`, `Purpose`, `DueDate` FROM `tblborrow` br,`tblbooks` b,`tblborrower` bw  WHERE br.AccessionNo=b.AccessionNo AND br.`BorrowerId`=bw.`BorrowerId` AND  Date(`DateBorrowed`) = date('now','localtime') ",
                "Weekly" => "SELECT br.`AccessionNo`, `BookTitle`, `BookDesc` as 'Description',(`Firstname` || ' ' || `Lastname`) as 'Borrower',`NoCopies`, `DateBorrowed`, `Purpose`, `DueDate` FROM `tblborrow` br,`tblbooks` b,`tblborrower` bw  WHERE br.AccessionNo=b.AccessionNo AND br.`BorrowerId`=bw.`BorrowerId` AND  strftime('%w',`DateBorrowed`) BETWEEN '1' AND '5' AND strftime('%m',DateBorrowed) = strftime('%m','now','localtime')",
                "Monthly" => "SELECT br.`AccessionNo`, `BookTitle`, `BookDesc` as 'Description',(`Firstname` || ' ' || `Lastname`) as 'Borrower',`NoCopies`, `DateBorrowed`, `Purpose`, `DueDate` FROM `tblborrow` br,`tblbooks` b,`tblborrower` bw  WHERE br.AccessionNo=b.AccessionNo AND br.`BorrowerId`=bw.`BorrowerId` AND strftime('%m',DateBorrowed) = strftime('%m','now','localtime')",
                "DateRange" => "SELECT br.`AccessionNo`, `BookTitle`, `BookDesc` as 'Description',(`Firstname` || ' ' || `Lastname`) as 'Borrower',`NoCopies`, `DateBorrowed`, `Purpose`, `DueDate` FROM `tblborrow` br,`tblbooks` b,`tblborrower` bw  WHERE br.AccessionNo=b.AccessionNo AND br.`BorrowerId`=bw.`BorrowerId` AND  DATE(DateBorrowed) BETWEEN date(@start) AND date(@end)",
                _ => string.Empty
            };
            (string Name, object Value)[] parameters = request.Period == "DateRange" ? [("@start", request.Start.Date), ("@end", request.End.Date)] : [];
            string prefix = request.Period == "DateRange" ? "DateFilter" : request.Period;

            return Result<GetBorrowedBooksReportResponse>.Success(
                new(
                connection.ReadTable(query, parameters),
                prefix + "Borrowed"));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetBorrowedBooksReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetBorrowedBooksReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
