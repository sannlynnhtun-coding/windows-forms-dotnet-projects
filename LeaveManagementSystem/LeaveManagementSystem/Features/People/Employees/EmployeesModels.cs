using System.Collections.Generic;
using System.Data;
using System;

namespace LeaveManagementSystem.Features.People.Employees;

#region CreateEmployee contracts

public sealed record CreateEmployeeRequest(
    string Id,
    string Firstname,
    string Lastname,
    string MiddleName,
    string Address,
    string Contact,
    string Status,
    DateTime BirthDate,
    string BirthPlace,
    string Gender,
    string EmergencyContact,
    string DailyRate,
    string PaymentMethod,
    string Position,
    string Department,
    string WorkType,
    DateTime HiredDate);

public sealed record CreateEmployeeResponse(string Id);

#endregion

#region DeleteEmployee contracts

public sealed record DeleteEmployeeRequest(string Id);

public sealed record DeleteEmployeeResponse(string Id);

#endregion

#region GetAllEmployeesReport contracts

public sealed record GetAllEmployeesReportRequest();

public sealed record GetAllEmployeesReportResponse(DataTable Table);

#endregion

#region GetEmployeeDetails contracts

public sealed record GetEmployeeDetailsRequest(string Id);

public sealed record GetEmployeeDetailsResponse(DataTable Table);

#endregion

#region GetEmployees contracts

public sealed record GetEmployeesRequest(string Search);

public sealed record GetEmployeesResponse(DataTable Table);

#endregion

#region GetNextEmployeeNumber contracts

public sealed record GetNextEmployeeNumberRequest();

public sealed record GetNextEmployeeNumberResponse(string Id);

#endregion

#region GetSelectedEmployeeReport contracts

public sealed record GetSelectedEmployeeReportRequest(string Id);

public sealed record GetSelectedEmployeeReportResponse(DataTable Table);

#endregion

#region UpdateEmployee contracts

public sealed record UpdateEmployeeRequest(
    string Id,
    string Firstname,
    string Lastname,
    string MiddleName,
    string Address,
    string Contact,
    string Status,
    DateTime BirthDate,
    string BirthPlace,
    string Gender,
    string EmergencyContact,
    string DailyRate,
    string PaymentMethod,
    string Position,
    string Department,
    string WorkType,
    DateTime HiredDate);

public sealed record UpdateEmployeeResponse(string Id);

#endregion
