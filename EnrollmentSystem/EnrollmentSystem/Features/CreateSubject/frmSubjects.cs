using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem;

public partial class frmSubjects : Form
{
    private readonly IServiceProvider services;

    public frmSubjects() : this(AppServices.Provider)
    {
    }

    public frmSubjects(IServiceProvider services)
    {
        #region Initialize frm Subjects

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmSubjects_Load(object sender, EventArgs e) => tsNew_Click(sender, e);

    private void tsNew_Click(object sender, EventArgs e)
    {
        #region ts New Click

        LoadChoices();

        txtsujCode.Clear();

        txtsubjDesc.Clear();

        #endregion
    }

    private void tsList_Click(object sender, EventArgs e) => Close();
}
