using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem;

public partial class frmEnrollStudents : Form
{
    private readonly IServiceProvider services;

    public frmEnrollStudents() : this(AppServices.Provider)
    {
    }

    public frmEnrollStudents(IServiceProvider services)
    {
        #region Initialize frm Enroll Students

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private string studentId = "";

    private bool loading;

    private void frmEnrollStudents_Load(object sender, EventArgs e) => txtsearch_TextChanged(sender, e);

    private void dtgList_Click(object sender, EventArgs e)
    {
    }

    private void cboLevel_SelectedIndexChanged(object sender, EventArgs e)
    {
    }

    private void cboLevel_SelectedValueChanged(object sender, EventArgs e)
    {
        #region cbo Level Selected Value Changed

        if (loading)
            return;

        LoadSubjects();

        LoadSections();

        #endregion
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        #region btn Clear Click

        loading = true;

        studentId = "";

        GroupBox1.ClearInputFields();

        GroupBox4.ClearInputFields();

        cboLevel.Text = "";

        cbosection.Text = "";

        cbosy.Text = "";

        dtgSubject.DataSource = null;

        loading = false;

        #endregion
    }
}
