using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.GetStudents;

namespace EnrollmentSystem;

public partial class frmListofStudents
{
    private void tsFind_Click(object sender, EventArgs e)
    {
        #region ts Find Click

        var result = services.GetRequiredService<GetStudentsService>().Execute(new(tsSearch.Text));

        if (result.IsSuccess)
            FormUi.Bind(dtgList, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
