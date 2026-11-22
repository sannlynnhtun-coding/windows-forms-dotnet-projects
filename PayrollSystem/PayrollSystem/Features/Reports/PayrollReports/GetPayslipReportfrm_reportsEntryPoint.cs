using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared;

namespace PayrollSystem;

public partial class frm_reports
{
    private void btnPayslip_Click(object sender, EventArgs e)
    {
        #region btn Payslip Click

        var result = payslip.GetPayslipReport(new());

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        RenderReport(result.Data.Table, "payslip");

        #endregion
    }
}
