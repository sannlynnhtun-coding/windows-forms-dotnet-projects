using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared.Presentation;
using PayrollSystem.Shared;

namespace PayrollSystem;

public partial class frm_Employees
{
    private void btnempsave_Click(object sender, EventArgs e)
    {
        #region btnempsave Click

        var result = createEmployee.Execute(
            new(
            txtcode.Text,
            txtfname.Text,
            txtlname.Text,
            txtmname.Text,
            txtaddress.Text,
            txtcontact.Text,
            txtstatus.Text,
            dtpdbirth.Value.Date,
            txtbplace.Text,
            rdomale.Checked ? "Male" : "Female",
            txtage.Text,
            txtemerg.Text,
            txtdrate.Text,
            txtpmethod.Text,
            txtposition.Text,
            txtworkstatus.Text,
            dtpdhired.Value.Date));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnempnew_Click(sender, e);

        #endregion
    }
}
