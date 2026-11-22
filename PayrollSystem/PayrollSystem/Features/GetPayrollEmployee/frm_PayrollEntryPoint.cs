using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared.Presentation;
using PayrollSystem.Shared;

namespace PayrollSystem;

public partial class frm_Payroll
{
    private void txtPAssignCode_TextChanged(object sender, EventArgs e)
    {
        #region txt PAssign Code Text Changed

        if (binding)
            return;

        var result = employee.Execute(new(txtPAssignCode.Text));

        if (!result.IsSuccess)
        {
            if (result.IsSystemError)
                MessageBox.Show(result.Message);

            string code = txtPAssignCode.Text;

            Button2_Click(sender, e);

            binding = true;

            txtPAssignCode.Text = code;

            binding = false;

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtPRateperday.Text = Convert.ToString(row["d_rate"]);

        txtPPayPeriod.Text = Convert.ToString(row["p_method"]);

        txtPEmployeeName.Text = Convert.ToString(row["EmployeeName"]);

        Recalculate();

        #endregion
    }
}
