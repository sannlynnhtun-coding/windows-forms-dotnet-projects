using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.CreateUser;

namespace EnrollmentSystem;

public partial class frmUser
{
    private void CreateUser()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<CreateUserService>().Execute(
            new(
            txtName.Text,
            txtUname.Text,
            txtPass.Text,
            cboType.Text));

        #endregion

        #region Apply operation changes

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            tsNew_Click(this, EventArgs.Empty);

        #endregion
    }
}
