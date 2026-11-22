using System.Data;
using System;

namespace PayrollSystem.Features.People.Employees;

#region CreateEmployee contracts

public sealed record CreateEmployeeRequest(
    string Code,
    string Firstname,
    string Lastname,
    string MiddleName,
    string Address,
    string Contact,
    string Status,
    DateTime BirthDate,
    string BirthPlace,
    string Gender,
    string Age,
    string EmergencyContact,
    string DailyRate,
    string PaymentMethod,
    string Position,
    string WorkStatus,
    DateTime HiredDate);

public sealed record CreateEmployeeResponse(string Code);

#endregion

#region DeleteEmployee contracts

public sealed record DeleteEmployeeRequest(string Code);

public sealed record DeleteEmployeeResponse(string Code);

#endregion

#region GetEmployeeDetails contracts

public sealed record GetEmployeeDetailsRequest(string Code);

public sealed record GetEmployeeDetailsResponse(DataTable Table);

#endregion

#region GetEmployees contracts

public sealed record GetEmployeesRequest(string Search);

public sealed record GetEmployeesResponse(DataTable Table);

#endregion

#region UpdateEmployee contracts

public sealed record UpdateEmployeeRequest(
    string Code,
    string Firstname,
    string Lastname,
    string MiddleName,
    string Address,
    string Contact,
    string Status,
    DateTime BirthDate,
    string BirthPlace,
    string Gender,
    string Age,
    string EmergencyContact,
    string DailyRate,
    string PaymentMethod,
    string Position,
    string WorkStatus,
    DateTime HiredDate);

public sealed record UpdateEmployeeResponse(string Code);

#endregion
