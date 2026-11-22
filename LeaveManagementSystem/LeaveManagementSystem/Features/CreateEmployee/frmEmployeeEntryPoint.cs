using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.CreateEmployee;

namespace LeaveManagementSystem;

public partial class frmEmployee
{
    private void CreateEmployee()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<CreateEmployeeService>().Execute(
            new(
            txtcode.Text,
            txtfname.Text,
            txtlname.Text,
            txtmname.Text,
            txtaddress.Text,
            txtcontact.Text,
            txtstatus.Text,
            dtpdbirth.Value,
            txtbplace.Text,
            rdomale.Checked ? "MALE" : "FEMALE",
            txtemerg.Text,
            txtdrate.Text,
            txtpmethod.Text,
            txtposition.Text,
            cbodeaprtment.Text,
            cbowtype.Text,
            dtpdhired.Value));

        #endregion

        #region Apply operation changes

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            btnClear_Click(this, EventArgs.Empty);

        #endregion
    }
}
