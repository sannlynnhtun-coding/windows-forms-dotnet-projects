using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.Leave.LeaveApplications;

namespace LeaveManagementSystem;

public partial class frmApplyLeave
{
    private void txtEmployeeId_TextChanged(object sender, EventArgs e)
    {
        #region txt Employee Id Text Changed

        var result = services.GetRequiredService<LeaveApplicationsGetLeaveEmployeeService>().GetLeaveEmployee(
            new(
            txtEmployeeId.Text));

        txtposition.Clear();

        txtsalary.Clear();

        txtdepartment.Clear();

        rdowithPay.Enabled = false;

        if (result.IsSuccess)
        {
            var row = result.Data.Table.Rows[0];

            txtposition.Text = Convert.ToString(row["position"]);

            txtsalary.Text = Convert.ToString(row["d_rate"]);

            txtdepartment.Text = Convert.ToString(row["DEPARTMENT"]);

            rdowithPay.Enabled = Convert.ToString(row["w_type"]) == "Regular";
        }
        else if (result.IsSystemError)
            MessageBox.Show(result.Message);

        if (!rdowithPay.Enabled)
            rdowithPay.Checked = false;

        #endregion
    }
}
