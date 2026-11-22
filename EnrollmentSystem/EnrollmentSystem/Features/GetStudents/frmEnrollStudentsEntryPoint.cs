using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.GetStudents;

namespace EnrollmentSystem;

public partial class frmEnrollStudents
{
    private void txtsearch_TextChanged(object sender, EventArgs e)
    {
        #region txtsearch Text Changed

        var result = services.GetRequiredService<GetStudentsService>().Execute(new(txtsearch.Text));

        if (result.IsSuccess)
            FormUi.Bind(dtgList, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
