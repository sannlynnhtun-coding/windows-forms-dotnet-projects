using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.GetUsers;

namespace EnrollmentSystem;

public partial class frmUser
{
    private void tsNew_Click(object sender, EventArgs e)
    {
        #region ts New Click

        FormUi.Clear(GroupBox1);

        lblId.Text = "";

        var result = services.GetRequiredService<GetUsersService>().Execute(new());

        if (result.IsSuccess)
        {
            FormUi.Bind(dtglist, result.Data.Table);

            FormUi.Hide(dtglist, 0);
        }
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
