using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared.Presentation;
using PayrollSystem.Shared;

namespace PayrollSystem;

public partial class frm_Employees
{
    private void btndelete_Click(object sender, EventArgs e)
    {
        #region btndelete Click

        var result = deleteEmployee.Execute(new(Convert.ToString(dtgemplist.CurrentRow?.Cells[0].Value)));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnempnew_Click(sender, e);

        #endregion
    }
}
