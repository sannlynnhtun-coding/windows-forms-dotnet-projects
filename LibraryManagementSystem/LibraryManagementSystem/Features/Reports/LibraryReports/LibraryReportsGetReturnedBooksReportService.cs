using Shared;
using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Reports.LibraryReports;

public sealed class LibraryReportsGetReturnedBooksReportService(IDatabaseConnections connections)
{
    public Result<GetReturnedBooksReportResponse> GetReturnedBooksReport(GetReturnedBooksReportRequest request)
    {
        #region Validate input

        if (request.Period is not ("Daily" or "Weekly" or "Monthly" or "DateRange"))
            return Result<GetReturnedBooksReportResponse>.InvalidDataError("Select a report period.");

        if (request.Period == "DateRange" && request.End.Date < request.Start.Date)
            return Result<GetReturnedBooksReportResponse>.ValidationError("End date must not be before start date.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            string query = request.Period switch
            {
                "Daily" => "SELECT bw.`BorrowerId`, `Firstname`, `Lastname`,DateBorrowed,b.`AccessionNo`,`BookTitle`, `BookDesc`,r.`NoCopies`, `DateReturned`  FROM `tblreturn` r, `tblborrow` br,`tblborrower` bw, `tblbooks` b  WHERE r.`BorrowId`=br.`BorrowId` AND br.`AccessionNo`=b.`AccessionNo` AND br.`BorrowerId`=bw.`BorrowerId` AND br.`Status` = 'Returned' AND Date(`DateReturned`) = date('now','localtime') ",
                "Weekly" => "SELECT bw.`BorrowerId`, `Firstname`, `Lastname`,DateBorrowed,b.`AccessionNo`,`BookTitle`, `BookDesc`,r.`NoCopies`, `DateReturned`  FROM `tblreturn` r, `tblborrow` br,`tblborrower` bw, `tblbooks` b  WHERE r.`BorrowId`=br.`BorrowId` AND br.`AccessionNo`=b.`AccessionNo` AND br.`BorrowerId`=bw.`BorrowerId` AND br.`Status` = 'Returned' AND strftime('%w',`DateReturned`) BETWEEN '1' AND '5' AND strftime('%m',DateReturned) = strftime('%m','now','localtime')",
                "Monthly" => "SELECT bw.`BorrowerId`, `Firstname`, `Lastname`,DateBorrowed,b.`AccessionNo`,`BookTitle`, `BookDesc`,r.`NoCopies`, `DateReturned`  FROM `tblreturn` r, `tblborrow` br,`tblborrower` bw, `tblbooks` b  WHERE r.`BorrowId`=br.`BorrowId` AND br.`AccessionNo`=b.`AccessionNo` AND br.`BorrowerId`=bw.`BorrowerId` AND br.`Status` = 'Returned' AND strftime('%m',DateReturned) = strftime('%m','now','localtime')",
                "DateRange" => "SELECT bw.`BorrowerId`, `Firstname`, `Lastname`,DateBorrowed,b.`AccessionNo`,`BookTitle`, `BookDesc`,r.`NoCopies`, `DateReturned`  FROM `tblreturn` r, `tblborrow` br,`tblborrower` bw, `tblbooks` b  WHERE r.`BorrowId`=br.`BorrowId` AND br.`AccessionNo`=b.`AccessionNo` AND br.`BorrowerId`=bw.`BorrowerId` AND br.`Status` = 'Returned' AND  DATE(DateReturned) BETWEEN date(@start) AND date(@end) ",
                _ => string.Empty
            };
            (string Name, object Value)[] parameters = request.Period == "DateRange" ? [("@start", request.Start.Date), ("@end", request.End.Date)] : [];
            string prefix = request.Period == "DateRange" ? "DateFilter" : request.Period;

            return Result<GetReturnedBooksReportResponse>.Success(
                new(
                connection.ReadTable(query, parameters),
                prefix + "Returned"));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetReturnedBooksReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetReturnedBooksReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
