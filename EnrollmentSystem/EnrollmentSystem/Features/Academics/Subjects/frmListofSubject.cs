using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem;

public partial class frmListofSubject : Form
{
    private readonly IServiceProvider services;

    public frmListofSubject() : this(AppServices.Provider)
    {
    }

    public frmListofSubject(IServiceProvider services)
    {
        #region Initialize frm Listof Subject

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmListofSubject_Load(object sender, EventArgs e) => ToolStripButton1_Click(sender, e);

    private void tsAdd_Click(object sender, EventArgs e)
    {
        #region ts Add Click

        using var screen = services.GetRequiredService<frmSubjects>();

        screen.ShowDialog(this);

        ToolStripButton1_Click(sender, e);

        #endregion
    }

    private void tsEdit_Click(object sender, EventArgs e)
    {
        #region ts Edit Click

        if (dtgList.CurrentRow is null)
            return;

        using var screen = services.GetRequiredService<Func<string, frmEditSubject>>()(
            Convert.ToString(
            dtgList.CurrentRow.Cells[0].Value));

        screen.ShowDialog(this);

        ToolStripButton1_Click(sender, e);

        #endregion
    }
}
