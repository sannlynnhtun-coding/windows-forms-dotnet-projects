using System;
using System.Data;


namespace PayrollSystem.Features.UpdateEmployee;

#region Data contracts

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
