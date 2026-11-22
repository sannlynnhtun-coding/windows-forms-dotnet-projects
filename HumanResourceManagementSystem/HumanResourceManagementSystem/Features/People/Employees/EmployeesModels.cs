using System.Collections.Generic;
using System.Data;
using System;

namespace HumanResourceManagementSystem.Features.People.Employees;

#region CreateEmployee contracts

public sealed record CreateEmployeeRequest(
    string EMPID,
    string DEPID,
    string NIC,
    string CONFIRM,
    string FIRSTNAME,
    string LASTNAME,
    string FULLNAME,
    string SEX,
    string MSTATUS,
    DateTime DOB,
    string ADDRESS,
    string CITY,
    string COUNTRY,
    string BUSNUMBER,
    string HOMENUMBER,
    string BASIC,
    string DESIGNATION);

public sealed record CreateEmployeeResponse(int AffectedRows);

#endregion

#region DeleteEmployee contracts

public sealed record DeleteEmployeeRequest(string NIC);

public sealed record DeleteEmployeeResponse(int AffectedRows);

#endregion

#region FindEmployees contracts

public sealed record FindEmployeesRequest(string NIC);

public sealed record FindEmployeesResponse(DataTable Table);

#endregion

#region GetEmployeeDetails contracts

public sealed record GetEmployeeDetailsRequest(string Search);

public sealed record GetEmployeeDetailsResponse(DataTable Table);

#endregion

#region GetEmployees contracts

public sealed record GetEmployeesRequest();

public sealed record GetEmployeesResponse(DataTable Table);

#endregion

#region UpdateEmployee contracts

public sealed record UpdateEmployeeRequest(
    string EMPID,
    string DEPID,
    string NIC,
    string CONFIRM,
    string FIRSTNAME,
    string LASTNAME,
    string FULLNAME,
    string SEX,
    string MSTATUS,
    DateTime DOB,
    string ADDRESS,
    string CITY,
    string COUNTRY,
    string BUSNUMBER,
    string BASIC,
    string DESIGNATION);

public sealed record UpdateEmployeeResponse(int AffectedRows);

#endregion
