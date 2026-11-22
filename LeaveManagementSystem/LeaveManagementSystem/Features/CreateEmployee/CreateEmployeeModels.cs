using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.CreateEmployee;

#region Data contracts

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
