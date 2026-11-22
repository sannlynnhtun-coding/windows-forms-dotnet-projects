using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.GetLevels;

namespace EnrollmentSystem;

public partial class frmLevel
{
    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        #region txt Search Text Changed

        var result = services.GetRequiredService<GetLevelsService>().Execute(new(txtSearch.Text));

        if (result.IsSuccess)
            FormUi.Bind(dtgList, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
