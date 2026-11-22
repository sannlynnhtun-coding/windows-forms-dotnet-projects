using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem;

public partial class frmListofStudents : Form
{
    private readonly IServiceProvider services;

    public frmListofStudents() : this(AppServices.Provider)
    {
    }

    public frmListofStudents(IServiceProvider services)
    {
        #region Initialize frm Listof Students

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmListofStudents_Load(object sender, EventArgs e) => tsFind_Click(sender, e);

    private void tsAdd_Click(object sender, EventArgs e)
    {
        #region ts Add Click

        using var screen = services.GetRequiredService<frmAddStudent>();

        screen.ShowDialog(this);

        tsFind_Click(sender, e);

        #endregion
    }

    private void ToolStripButton2_Click(object sender, EventArgs e)
    {
        #region Validate input

        if (dtgList.CurrentRow is null)
            return;

        #endregion

        #region Prepare operation data

        using var screen = services.GetRequiredService<Func<string, frmEditStudent>>()(
            Convert.ToString(
            dtgList.CurrentRow.Cells[0].Value));

        #endregion

        #region Apply operation changes

        screen.ShowDialog(this);

        tsFind_Click(sender, e);

        #endregion
    }

    private void dtgList_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        #region dtg List Cell Click

        tsDelete.Enabled = e.RowIndex >= 0;

        #endregion
    }
}
