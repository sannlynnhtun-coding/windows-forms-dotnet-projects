using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.GetSubjects;

namespace EnrollmentSystem;

public partial class frmListofSubject
{
    private void ToolStripButton1_Click(object sender, EventArgs e)
    {
        #region Prepare result

        var result = services.GetRequiredService<GetSubjectsService>().Execute(new(tsSearch.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            FormUi.Bind(dtgList, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
