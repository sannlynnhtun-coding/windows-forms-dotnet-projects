using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Administration.Users;

namespace EnrollmentSystem;

public partial class frmUser
{
    private void CreateUser()
    {
        #region Prepare result

        var result = services.GetRequiredService<UsersCreateUserService>().CreateUser(
            new(
            txtName.Text,
            txtUname.Text,
            txtPass.Text,
            cboType.Text));

        #endregion

        #region Show

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            tsNew_Click(this, EventArgs.Empty);

        #endregion
    }
}
