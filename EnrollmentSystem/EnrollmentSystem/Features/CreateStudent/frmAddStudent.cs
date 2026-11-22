using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem;

public partial class frmAddStudent : Form
{
    private readonly IServiceProvider services;

    public frmAddStudent() : this(AppServices.Provider)
    {
    }

    public frmAddStudent(IServiceProvider services)
    {
        #region Initialize frm Add Student

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmAddStudent_Load(object sender, EventArgs e) => tsNew_Click(sender, e);

    private void ts_Close_Click(object sender, EventArgs e) => Close();
}
