using Shared;
using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Reports.LibraryReports;

public sealed class LibraryReportsGetOverdueBooksReportService(IDatabaseConnections connections)
{
    public Result<GetOverdueBooksReportResponse> GetOverdueBooksReport(GetOverdueBooksReportRequest request)
    {
        #region Validate input

        if (request.Period is not ("Daily" or "Weekly" or "Monthly" or "DateRange"))
            return Result<GetOverdueBooksReportResponse>.InvalidDataError("Select a report period.");

        if (request.Period == "DateRange" && request.End.Date < request.Start.Date)
            return Result<GetOverdueBooksReportResponse>.ValidationError("End date must not be before start date.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            string query = request.Period switch
            {
                "Daily" => "SELECT br.`AccessionNo`, `BookTitle`, `BookDesc` as 'Description',(`Firstname` || ' ' || `Lastname`) as 'Borrower',`NoCopies`, `DateBorrowed`, `Purpose`, `DueDate` FROM `tblborrow` br,`tblbooks` b,`tblborrower` bw  WHERE br.AccessionNo=b.AccessionNo AND br.`BorrowerId`=bw.`BorrowerId` AND Remarks='Overdue'  AND Date(`DueDate`) = date('now','localtime') ",
                "Weekly" => "SELECT br.`AccessionNo`, `BookTitle`, `BookDesc` as 'Description',(`Firstname` || ' ' || `Lastname`) as 'Borrower',`NoCopies`, `DateBorrowed`, `Purpose`, `DueDate` FROM `tblborrow` br,`tblbooks` b,`tblborrower` bw  WHERE br.AccessionNo=b.AccessionNo AND br.`BorrowerId`=bw.`BorrowerId` AND Remarks='Overdue' AND strftime('%w',`DueDate`) BETWEEN '1' AND '5' AND strftime('%m',DueDate) = strftime('%m','now','localtime')",
                "Monthly" => "SELECT br.`AccessionNo`, `BookTitle`, `BookDesc` as 'Description',(`Firstname` || ' ' || `Lastname`) as 'Borrower',`NoCopies`, `DateBorrowed`, `Purpose`, `DueDate` FROM `tblborrow` br,`tblbooks` b,`tblborrower` bw  WHERE br.AccessionNo=b.AccessionNo AND br.`BorrowerId`=bw.`BorrowerId` AND Remarks='Overdue' AND  strftime('%m',DueDate) = strftime('%m','now','localtime')",
                "DateRange" => "SELECT br.`AccessionNo`, `BookTitle`, `BookDesc` as 'Description',(`Firstname` || ' ' || `Lastname`) as 'Borrower',`NoCopies`, `DateBorrowed`, `Purpose`, `DueDate` FROM `tblborrow` br,`tblbooks` b,`tblborrower` bw  WHERE br.AccessionNo=b.AccessionNo AND br.`BorrowerId`=bw.`BorrowerId` AND Remarks='Overdue'  AND DATE(DueDate) BETWEEN date(@start) AND date(@end)",
                _ => string.Empty
            };
            (string Name, object Value)[] parameters = request.Period == "DateRange" ? [("@start", request.Start.Date), ("@end", request.End.Date)] : [];
            string prefix = request.Period == "DateRange" ? "DateFilter" : request.Period;

            return Result<GetOverdueBooksReportResponse>.Success(
                new(
                connection.ReadTable(query, parameters),
                prefix + "Due"));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetOverdueBooksReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetOverdueBooksReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
