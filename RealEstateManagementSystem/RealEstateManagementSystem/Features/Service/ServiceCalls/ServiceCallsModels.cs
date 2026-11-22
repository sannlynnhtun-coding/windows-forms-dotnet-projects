using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Service.ServiceCalls;

#region CreateServiceCall contracts

public sealed record CreateServiceCallRequest(
    string ConnectionString,
    string CALLID,
    DateTime CALLDATE,
    string CALLTYPE,
    string WARANTYSTATUS,
    string CALLOF,
    string ACCOUNTID,
    string ACCOUNTNAME,
    string ADDRESS,
    string PHONE,
    string CONTACTPERSON,
    string SITE,
    string MOBILENO,
    string ITEMID,
    string ITEMNAME,
    string SERIALNO,
    string MODELNO,
    string OTHERDETAIL,
    string PROBLEM,
    string EMPLOYEEID,
    string EMPLOYEENAME,
    DateTime VISITDATE,
    DateTime VISITTIME,
    string CALLSTATUS,
    string PROBLEMFOUND,
    string CHARGES,
    string PAIDAMOUNT,
    string REPAIRDETAILS,
    string REMARKS,
    string APPROEXPENCES,
    string AGAINSTBILLNO,
    string BILLTOTALAMOUNT);

public sealed record CreateServiceCallResponse();

#endregion

#region DeleteServiceCall contracts

public sealed record DeleteServiceCallRequest(string ConnectionString, int Id);

public sealed record DeleteServiceCallResponse();

#endregion

#region GetNextServiceCallNumber contracts

public sealed record GetNextServiceCallNumberRequest(string ConnectionString);

public sealed record GetNextServiceCallNumberResponse(int Id);

#endregion

#region UpdateServiceCall contracts

public sealed record UpdateServiceCallRequest(
    string ConnectionString,
    string CALLID,
    DateTime CALLDATE,
    string CALLTYPE,
    string WARANTYSTATUS,
    string CALLOF,
    string ACCOUNTID,
    string ACCOUNTNAME,
    string ADDRESS,
    string PHONE,
    string CONTACTPERSON,
    string SITE,
    string MOBILENO,
    string ITEMID,
    string ITEMNAME,
    string SERIALNO,
    string MODELNO,
    string OTHERDETAIL,
    string PROBLEM,
    string EMPLOYEEID,
    string EMPLOYEENAME,
    DateTime VISITDATE,
    DateTime VISITTIME,
    string CALLSTATUS,
    string PROBLEMFOUND,
    string CHARGES,
    string PAIDAMOUNT,
    string REPAIRDETAILS,
    string REMARKS,
    string APPROEXPENCES,
    string AGAINSTBILLNO,
    string BILLTOTALAMOUNT);

public sealed record UpdateServiceCallResponse();

#endregion
