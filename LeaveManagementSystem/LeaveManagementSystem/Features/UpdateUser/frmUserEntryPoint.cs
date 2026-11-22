using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.UpdateUser;

namespace LeaveManagementSystem;

public partial class frmUser
{
    private void UpdateUser()
    {
        #region Update User

        var result = services.GetRequiredService<UpdateUserService>().Execute(
            new(
            txtId.Text,
            txtname.Text,
            txtusername.Text,
            txtpass.Text,
            txtrpass.Text,
            cboType.Text));

        MessageBox.Show(result.Message);

        #endregion
    }
}
