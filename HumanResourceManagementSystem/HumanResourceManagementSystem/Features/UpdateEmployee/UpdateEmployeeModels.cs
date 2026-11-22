using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.UpdateEmployee;

#region Data contracts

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
