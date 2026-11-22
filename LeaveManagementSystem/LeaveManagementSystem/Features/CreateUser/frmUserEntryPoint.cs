using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.CreateUser;

namespace LeaveManagementSystem;

public partial class frmUser
{
    private void CreateUser()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<CreateUserService>().Execute(
            new(
            txtId.Text,
            txtname.Text,
            txtusername.Text,
            txtpass.Text,
            txtrpass.Text,
            cboType.Text));

        #endregion

        #region Apply operation changes

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            tstripAdd_Click(this, EventArgs.Empty);

        #endregion
    }
}
