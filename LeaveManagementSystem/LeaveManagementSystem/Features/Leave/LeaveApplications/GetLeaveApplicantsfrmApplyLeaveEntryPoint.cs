using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.Leave.LeaveApplications;

namespace LeaveManagementSystem;

public partial class frmApplyLeave
{
    private void frmApplyLeave_Load(object sender, EventArgs e)
    {
        #region frm Apply Leave Load

        var result = services.GetRequiredService<LeaveApplicationsGetLeaveApplicantsService>().GetLeaveApplicants(new());

        if (result.IsSuccess)
        {
            var entries = new AutoCompleteStringCollection();

            foreach (DataRow row in result.Data.Table.Rows)
                entries.Add(Convert.ToString(row[0]));

            txtEmployeeId.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtEmployeeId.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtEmployeeId.AutoCompleteCustomSource = entries;
        }
        else
            MessageBox.Show(result.Message);

        btn_new_Click(sender, e);

        #endregion
    }
}
