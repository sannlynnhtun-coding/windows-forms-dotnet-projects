using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared.Presentation;
using PayrollSystem.Shared;

namespace PayrollSystem;

public partial class frm_Payroll
{
    private void btnPsave_Click(object sender, EventArgs e)
    {
        #region btn Psave Click

        var result = save.Execute(
            new(
            txtPAssignCode.Text,
            txttrancode.Text,
            txtPRateperday.Text,
            txtPNoDays.Text,
            txtPRegOtHr.Text,
            txtPholPayDay.Text,
            txtpcadvance.Text,
            txtpphic.Text,
            txtppagibig.Text,
            txtpdeduct1.Text,
            txtpdeduct2.Text,
            txtpdeduct3.Text,
            txtpdeduct4.Text,
            txtbvale.Text,
            txtpdeductname1.Text,
            txtpdeductname2.Text,
            txtpdeductname3.Text,
            txtpdeductname4.Text,
            txtpremarks.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            txtPAssignCode.Text = string.Empty;

        if (result.IsSuccess || result.IsDuplicateRecord)
            load_data();

        #endregion
    }
}
