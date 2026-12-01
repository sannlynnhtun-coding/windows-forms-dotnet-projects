using Shared;
using System;
using System.Data;
using System.Linq;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Reports.EmployeeReports;

public sealed class EmployeeReportsGetEmployeeReportService(IDatabaseConnections connections)
{
    public Result<GetEmployeeReportResponse> GetEmployeeReport(GetEmployeeReportRequest request)
    {
        #region Get Employee Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadReportTable(
                new HRMS_DBDataSet.Emp_DetailsDataTable(),
                "SELECT        Emp_Id, Dep_Id, NIC, Confirmation, First_Name, Last_Name, Full_Name, Sex, M_Sta, Age, D_O_Birth, Address, City, Country, Business_Number, Home_Number, \n                         Basic_sal, Designation\nFROM            Emp_Details\nWHERE        (Emp_Id = @empid)",
                ("@empid", request.EmployeeId));

            return Result<GetEmployeeReportResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetEmployeeReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEmployeeReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
