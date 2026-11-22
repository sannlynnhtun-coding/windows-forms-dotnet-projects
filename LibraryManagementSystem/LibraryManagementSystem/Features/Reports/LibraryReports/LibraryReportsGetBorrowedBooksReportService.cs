using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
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
                "Daily" => "SELECT br.`AccessionNo`, `BookTitle`, `BookDesc` as 'Description',Concat(`Firstname`,' ', `Lastname`) as 'Borrower',`NoCopies`, `DateBorrowed`, `Purpose`, `DueDate` FROM `tblborrow` br,`tblbooks` b,`tblborrower` bw  WHERE br.AccessionNo=b.AccessionNo AND br.`BorrowerId`=bw.`BorrowerId` AND  Date(`DateBorrowed`) = CURDATE() ",
                "Weekly" => "SELECT br.`AccessionNo`, `BookTitle`, `BookDesc` as 'Description',Concat(`Firstname`,' ', `Lastname`) as 'Borrower',`NoCopies`, `DateBorrowed`, `Purpose`, `DueDate` FROM `tblborrow` br,`tblbooks` b,`tblborrower` bw  WHERE br.AccessionNo=b.AccessionNo AND br.`BorrowerId`=bw.`BorrowerId` AND  DAYOFWEEK(  `DateBorrowed` ) IN ( 2, 3, 4, 5, 6 ) AND MONTH(DateBorrowed) = MONTH(Now())",
                "Monthly" => "SELECT br.`AccessionNo`, `BookTitle`, `BookDesc` as 'Description',Concat(`Firstname`,' ', `Lastname`) as 'Borrower',`NoCopies`, `DateBorrowed`, `Purpose`, `DueDate` FROM `tblborrow` br,`tblbooks` b,`tblborrower` bw  WHERE br.AccessionNo=b.AccessionNo AND br.`BorrowerId`=bw.`BorrowerId` AND MONTH(DateBorrowed) = MONTH(Now())",
                "DateRange" => "SELECT br.`AccessionNo`, `BookTitle`, `BookDesc` as 'Description',Concat(`Firstname`,' ', `Lastname`) as 'Borrower',`NoCopies`, `DateBorrowed`, `Purpose`, `DueDate` FROM `tblborrow` br,`tblbooks` b,`tblborrower` bw  WHERE br.AccessionNo=b.AccessionNo AND br.`BorrowerId`=bw.`BorrowerId` AND  DATE(DateBorrowed) BETWEEN @start AND @end",
                _ => string.Empty
            };
            (string Name, object Value)[] parameters = request.Period == "DateRange" ? [("@start", request.Start.Date), ("@end", request.End.Date)] : [];
            string prefix = request.Period == "DateRange" ? "DateFilter" : request.Period;

            return Result<GetBorrowedBooksReportResponse>.Success(
                new(
                connection.ReadTable(query, parameters),
                prefix + "Borrowed"));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
