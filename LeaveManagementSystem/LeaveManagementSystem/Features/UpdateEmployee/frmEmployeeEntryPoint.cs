using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.UpdateEmployee;

namespace LeaveManagementSystem;

public partial class frmEmployee
{
    private void UpdateEmployee()
    {
        #region Update Employee

        var result = services.GetRequiredService<UpdateEmployeeService>().Execute(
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

        MessageBox.Show(result.Message);

        #endregion
    }
}
