using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem;

public partial class frmEmployee : Form
{
    private readonly IServiceProvider services;

    private bool loading;

    public frmEmployee() : this("", "Add New Employee", AppServices.Provider)
    {
    }

    public frmEmployee(string id, string title) : this(id, title, AppServices.Provider)
    {
    }

    public frmEmployee(string id, string title, IServiceProvider services)
    {
        #region Initialize frm Employee

        this.services = services;

        loading = true;

        InitializeComponent();

        emptitle.Text = title;

        txtcode.Text = id;

        loading = false;

        #endregion
    }

    private void frmEmployee_Load(object sender, EventArgs e)
    {
        #region frm Employee Load

        LoadChoices();

        if (emptitle.Text == "Add New Employee")
            btnClear_Click(sender, e);
        else
            txtcode_TextChanged(sender, e);

        #endregion
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    private void btnSave_Click(object sender, EventArgs e)
    {
        #region btn Save Click

        if (emptitle.Text == "Add New Employee")
            CreateEmployee();
        else
            UpdateEmployee();

        #endregion
    }
}
