using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem;

public partial class frmEditStudent : Form
{
    private readonly IServiceProvider services;

    public frmEditStudent() : this(AppServices.Provider)
    {
    }

    public frmEditStudent(IServiceProvider services)
    {
        #region Initialize frm Edit Student

        this.services = services;

        InitializeComponent();

        #endregion
    }

    public frmEditStudent(string id, IServiceProvider services) : this(services)
    {
        #region Initialize frm Edit Student

        txtStudentId.Text = id;

        #endregion
    }

    public frmEditStudent(string id) : this(id, AppServices.Provider)
    {
    }

    private void frmEditStudent_Load(object sender, EventArgs e) => txtStudentId_TextChanged(sender, e);

    private void ts_Close_Click(object sender, EventArgs e) => Close();

    private void tsNew_Click(object sender, EventArgs e) => txtStudentId_TextChanged(sender, e);
}
