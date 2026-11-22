using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.Leave.LeaveApplications;

namespace LeaveManagementSystem;

public partial class frmApplyLeave
{
    private void button1_Click(object sender, EventArgs e)
    {
        #region button1 Click

        string format = rdoWithoutPay.Checked ? "Without Pay" : rdowithPay.Checked ? "With Pay" : "";
        string type = rdoSick.Checked ? "Sick" : rdoVacation.Checked ? "Vacation" : rdoFuneral.Checked ? "Funeral" : rdoPaternity.Checked ? "Paternity" : rdoMaternity.Checked ? "Maternity" : rdoAcidentOnDuty.Checked ? "AccidentOnDuty" : "";
        var result = services.GetRequiredService<LeaveApplicationsApplyLeaveService>().ApplyLeave(
            new(
            txtEmployeeId.Text,
            lblcode.Text,
            format,
            type,
            dtpdatestart.Value,
            dtpenddate.Value,
            dtpTimeFrom.Value,
            dtpTimeTo.Value,
            dtpNotfallWeekened.Value,
            txtreasons.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btn_new_Click(sender, e);

        #endregion
    }
}
