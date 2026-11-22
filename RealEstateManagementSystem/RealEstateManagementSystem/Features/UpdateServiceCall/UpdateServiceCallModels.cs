using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.UpdateServiceCall;

#region Data contracts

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
