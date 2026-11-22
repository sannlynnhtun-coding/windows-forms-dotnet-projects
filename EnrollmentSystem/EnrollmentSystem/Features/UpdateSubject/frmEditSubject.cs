using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem;

public partial class frmEditSubject : Form
{
    private readonly IServiceProvider services;

    public frmEditSubject() : this(AppServices.Provider)
    {
    }

    public frmEditSubject(IServiceProvider services)
    {
        #region Initialize frm Edit Subject

        this.services = services;

        InitializeComponent();

        #endregion
    }

    public frmEditSubject(string id, IServiceProvider services) : this(services)
    {
        #region Initialize frm Edit Subject

        txtSubjectID.Text = id;

        #endregion
    }

    public frmEditSubject(string id) : this(id, AppServices.Provider)
    {
    }

    private void frmEditSubject_Load(object sender, EventArgs e) => txtSubjectID_TextChanged(sender, e);

    private void tsAdd_Click(object sender, EventArgs e) => Close();
}
