using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem;

public partial class frmUser : Form
{
    private readonly IServiceProvider services;

    public frmUser() : this(AppServices.Provider)
    {
    }

    public frmUser(IServiceProvider services)
    {
        #region Initialize frm User

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmUser_Load(object sender, EventArgs e) => tsNew_Click(sender, e);

    private void tsClose_Click(object sender, EventArgs e) => Close();

    private void tsSave_Click(object sender, EventArgs e)
    {
        #region ts Save Click

        if (lblId.Text == "")
            CreateUser();
        else
            UpdateUser();

        #endregion
    }
}
