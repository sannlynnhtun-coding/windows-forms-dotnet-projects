using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.DeleteUser;

namespace EnrollmentSystem;

public partial class frmUser
{
    private void tsDelete_Click(object sender, EventArgs e)
    {
        #region ts Delete Click

        var result = services.GetRequiredService<DeleteUserService>().Execute(
            new(
            Convert.ToString(
            dtglist.CurrentRow?.Cells[0].Value) ?? ""));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            tsNew_Click(sender, e);

        #endregion
    }
}
