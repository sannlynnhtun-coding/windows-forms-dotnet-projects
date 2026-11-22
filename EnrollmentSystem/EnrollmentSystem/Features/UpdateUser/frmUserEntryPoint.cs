using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.UpdateUser;

namespace EnrollmentSystem;

public partial class frmUser
{
    private void UpdateUser()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<UpdateUserService>().Execute(
            new(
            lblId.Text,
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
