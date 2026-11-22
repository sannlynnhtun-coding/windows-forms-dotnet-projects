using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.People.Employees;

namespace LeaveManagementSystem;

public partial class frmEmployee
{
    private void CreateEmployee()
    {
        #region Prepare result

        var result = services.GetRequiredService<EmployeesCreateEmployeeService>().CreateEmployee(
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

        #region Show

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            btnClear_Click(this, EventArgs.Empty);

        #endregion
    }
}
