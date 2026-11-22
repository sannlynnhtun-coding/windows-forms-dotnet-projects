using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Enrollment.StudentEnrollment;

namespace EnrollmentSystem;

public partial class frmEnrolledStudents : Form
{
    private readonly IServiceProvider services;

    public frmEnrolledStudents() : this(AppServices.Provider)
    {
    }

    public frmEnrolledStudents(IServiceProvider services)
    {
        #region Initialize frm Enrolled Students

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmEnrolledStudents_Load(object sender, EventArgs e) => tsFind_Click(sender, e);

    private void tsFind_Click(object sender, EventArgs e)
    {
        #region ts Find Click

        var result = services.GetRequiredService<StudentEnrollmentGetEnrolledStudentsService>().GetEnrolledStudents(
            new(
            tsSearch.Text));

        if (result.IsSuccess)
            dtgList.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }

    private void tsPrint_Click(object sender, EventArgs e)
    {
        #region ts Print Click

        if (dtgList.CurrentRow is null)
            return;

        using var screen = services.GetRequiredService<Func<string, frmPrintEnrolledSubject>>()(
            Convert.ToString(
            dtgList.CurrentRow.Cells[0].Value));

        screen.ShowDialog(this);

        #endregion
    }
}
