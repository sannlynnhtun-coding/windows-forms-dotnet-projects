using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared;

namespace PayrollSystem;

public partial class frm_reports
{
    private void btnweeklypayroll_Click(object sender, EventArgs e)
    {
        #region btnweeklypayroll Click

        var result = weekly.GetWeeklyPayrollReport(new());

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        RenderReport(result.Data.Table, "weeklypayroll");

        #endregion
    }
}
