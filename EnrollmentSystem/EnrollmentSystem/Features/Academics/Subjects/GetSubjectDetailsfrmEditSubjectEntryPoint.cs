using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Academics.Subjects;

namespace EnrollmentSystem;

public partial class frmEditSubject
{
    private void txtSubjectID_TextChanged(object sender, EventArgs e)
    {
        #region txt Subject ID Text Changed

        if (txtSubjectID.Text.IsNullOrEmpty())
            return;

        LoadChoices();

        var result = services.GetRequiredService<SubjectsGetSubjectDetailsService>().GetSubjectDetails(
            new(
            txtSubjectID.Text));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtsujCode.Text = Convert.ToString(row["SUBJ_CODE"]);

        txtsubjDesc.Text = Convert.ToString(row["SUBJ_DESCRIPTION"]);

        cboYear.Text = Convert.ToString(row["YR"]);

        #endregion
    }
}
