using Shared;
using System;
using System.Data;
using System.Linq;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Service.ServiceCalls;

public sealed class ServiceCallsCreateServiceCallService(IDatabaseConnections connections)
{
    public Result<CreateServiceCallResponse> CreateServiceCall(CreateServiceCallRequest request)
    {
        #region Execute

        if (!int.TryParse(request.CALLID, out var callId) || callId <= 0
            || !int.TryParse(request.ACCOUNTID, out var accountId)
            || accountId <= 0
            || !int.TryParse(request.ITEMID, out var itemId)
            || itemId <= 0
            || !int.TryParse(request.EMPLOYEEID, out var employeeId)
            || employeeId <= 0)
            return Result<CreateServiceCallResponse>.ValidationError(
                "Select a call number, customer, item and employee.");

        try
        {
            using var connection = connections.CreateConnection(request.ConnectionString);

            connection.Open();

            var schema = connection.GetSchema("Columns");
            var columns = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (DataRow column in schema.Rows)
                if (Convert.ToString(column["TABLE_NAME"]).Equals("CallRecorder", StringComparison.OrdinalIgnoreCase))
                    columns.Add(Convert.ToString(column["COLUMN_NAME"]));

            var fields = new System.Collections.Generic.List<string>();
            var parameters = new System.Collections.Generic.List<(string Name, object Value)>();

            void Add(string column, object value)
            {
                #region Add

                fields.Add(column);

                parameters.Add(("@" + column, value));

                #endregion
            }

            if (columns.Contains("CALLID"))
                Add("CALLID", callId);

            if (columns.Contains("CALLDATE"))
                Add("CALLDATE", request.CALLDATE);

            if (columns.Contains("CALLTYPE"))
                Add("CALLTYPE", request.CALLTYPE);
            else if (!request.CALLTYPE.IsNullOrEmpty() && request.CALLTYPE != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the CALLTYPE field. Upgrade its schema before saving that detail.");

            if (columns.Contains("WARANTYSTATUS"))
                Add("WARANTYSTATUS", request.WARANTYSTATUS);
            else if (!request.WARANTYSTATUS.IsNullOrEmpty() && request.WARANTYSTATUS != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the WARANTYSTATUS field. Upgrade its schema before saving that detail.");

            if (columns.Contains("CALLOF"))
                Add("CALLOF", request.CALLOF);
            else if (!request.CALLOF.IsNullOrEmpty() && request.CALLOF != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the CALLOF field. Upgrade its schema before saving that detail.");

            if (columns.Contains("ACCOUNTID"))
                Add("ACCOUNTID", accountId);

            if (columns.Contains("ACCOUNTNAME"))
                Add("ACCOUNTNAME", request.ACCOUNTNAME);
            else if (!request.ACCOUNTNAME.IsNullOrEmpty() && request.ACCOUNTNAME != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the ACCOUNTNAME field. Upgrade its schema before saving that detail.");

            if (columns.Contains("ADDRESS"))
                Add("ADDRESS", request.ADDRESS);

            if (columns.Contains("PHONE"))
                Add("PHONE", request.PHONE);
            else if (columns.Contains("PHONENO"))
                Add("PHONENO", request.PHONE);
            else if (!request.PHONE.IsNullOrEmpty() && request.PHONE != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the PHONE field. Upgrade its schema before saving that detail.");

            if (columns.Contains("CONTACTPERSON"))
                Add("CONTACTPERSON", request.CONTACTPERSON);
            else if (!request.CONTACTPERSON.IsNullOrEmpty() && request.CONTACTPERSON != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the CONTACTPERSON field. Upgrade its schema before saving that detail.");

            if (columns.Contains("SITE"))
                Add("SITE", request.SITE);
            else if (!request.SITE.IsNullOrEmpty() && request.SITE != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the SITE field. Upgrade its schema before saving that detail.");

            if (columns.Contains("MOBILENO"))
                Add("MOBILENO", request.MOBILENO);
            else if (!request.MOBILENO.IsNullOrEmpty() && request.MOBILENO != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the MOBILENO field. Upgrade its schema before saving that detail.");

            if (columns.Contains("ITEMID"))
                Add("ITEMID", itemId);

            if (columns.Contains("ITEMNAME"))
                Add("ITEMNAME", request.ITEMNAME);
            else if (!request.ITEMNAME.IsNullOrEmpty() && request.ITEMNAME != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the ITEMNAME field. Upgrade its schema before saving that detail.");

            if (columns.Contains("SERIALNO"))
                Add("SERIALNO", request.SERIALNO);
            else if (!request.SERIALNO.IsNullOrEmpty() && request.SERIALNO != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the SERIALNO field. Upgrade its schema before saving that detail.");

            if (columns.Contains("MODELNO"))
                Add("MODELNO", request.MODELNO);
            else if (!request.MODELNO.IsNullOrEmpty() && request.MODELNO != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the MODELNO field. Upgrade its schema before saving that detail.");

            if (columns.Contains("OTHERDETAIL"))
                Add("OTHERDETAIL", request.OTHERDETAIL);
            else if (!request.OTHERDETAIL.IsNullOrEmpty() && request.OTHERDETAIL != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the OTHERDETAIL field. Upgrade its schema before saving that detail.");

            if (columns.Contains("PROBLEM"))
                Add("PROBLEM", request.PROBLEM);
            else if (!request.PROBLEM.IsNullOrEmpty() && request.PROBLEM != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the PROBLEM field. Upgrade its schema before saving that detail.");

            if (columns.Contains("EMPLOYEEID"))
                Add("EMPLOYEEID", employeeId);

            if (columns.Contains("EMPLOYEENAME"))
                Add("EMPLOYEENAME", request.EMPLOYEENAME);
            else if (!request.EMPLOYEENAME.IsNullOrEmpty() && request.EMPLOYEENAME != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the EMPLOYEENAME field. Upgrade its schema before saving that detail.");

            if (columns.Contains("VISITDATE"))
                Add("VISITDATE", request.VISITDATE);

            if (columns.Contains("VISITTIME"))
                Add("VISITTIME", request.VISITTIME);
            else if (columns.Contains("CALLTIME"))
                Add("CALLTIME", request.VISITTIME);

            if (columns.Contains("CALLSTATUS"))
                Add("CALLSTATUS", request.CALLSTATUS);
            else if (!request.CALLSTATUS.IsNullOrEmpty() && request.CALLSTATUS != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the CALLSTATUS field. Upgrade its schema before saving that detail.");

            if (columns.Contains("PROBLEMFOUND"))
                Add("PROBLEMFOUND", request.PROBLEMFOUND);
            else if (!request.PROBLEMFOUND.IsNullOrEmpty() && request.PROBLEMFOUND != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the PROBLEMFOUND field. Upgrade its schema before saving that detail.");

            if (columns.Contains("CHARGES"))
                Add("CHARGES", request.CHARGES);
            else if (!request.CHARGES.IsNullOrEmpty() && request.CHARGES != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the CHARGES field. Upgrade its schema before saving that detail.");

            if (columns.Contains("PAIDAMOUNT"))
                Add("PAIDAMOUNT", request.PAIDAMOUNT);
            else if (!request.PAIDAMOUNT.IsNullOrEmpty() && request.PAIDAMOUNT != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the PAIDAMOUNT field. Upgrade its schema before saving that detail.");

            if (columns.Contains("REPAIRDETAILS"))
                Add("REPAIRDETAILS", request.REPAIRDETAILS);
            else if (!request.REPAIRDETAILS.IsNullOrEmpty() && request.REPAIRDETAILS != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the REPAIRDETAILS field. Upgrade its schema before saving that detail.");

            if (columns.Contains("REMARKS"))
                Add("REMARKS", request.REMARKS);
            else if (!request.REMARKS.IsNullOrEmpty() && request.REMARKS != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the REMARKS field. Upgrade its schema before saving that detail.");

            if (columns.Contains("APPROEXPENCES"))
                Add("APPROEXPENCES", request.APPROEXPENCES);
            else if (!request.APPROEXPENCES.IsNullOrEmpty() && request.APPROEXPENCES != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the APPROEXPENCES field. Upgrade its schema before saving that detail.");

            if (columns.Contains("AGAINSTBILLNO"))
                Add("AGAINSTBILLNO", request.AGAINSTBILLNO);
            else if (!request.AGAINSTBILLNO.IsNullOrEmpty() && request.AGAINSTBILLNO != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the AGAINSTBILLNO field. Upgrade its schema before saving that detail.");

            if (columns.Contains("BILLTOTALAMOUNT"))
                Add("BILLTOTALAMOUNT", request.BILLTOTALAMOUNT);
            else if (!request.BILLTOTALAMOUNT.IsNullOrEmpty() && request.BILLTOTALAMOUNT != "0")
                return Result<CreateServiceCallResponse>.InvalidDataError(
                    "The selected database does not contain the BILLTOTALAMOUNT field. Upgrade its schema before saving that detail.");

            using var transaction = connection.BeginTransaction();

            using (var duplicate = connection.CreateSqlCommand(
                transaction,
                "SELECT COUNT(*) FROM CallRecorder WHERE CALLID=@id",
                ("@id", callId)))
                if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
                    return Result<CreateServiceCallResponse>.DuplicateRecordError("Call number already exists.");

            string query = "INSERT INTO CallRecorder (" + string.Join(",", fields.Select(f => "[" + f + "]")) + ") VALUES (" + string.Join(
                ",",
                fields.Select(f => "@" + f)) + ")";
            using var command = connection.CreateSqlCommand(transaction, query, parameters.ToArray());

            if (command.ExecuteNonQuery() == 0)
                return Result<CreateServiceCallResponse>.NotFoundError("Call not found.");

            transaction.Commit();

            return Result<CreateServiceCallResponse>.Success(new(), "Call saved.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<CreateServiceCallResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateServiceCallResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
