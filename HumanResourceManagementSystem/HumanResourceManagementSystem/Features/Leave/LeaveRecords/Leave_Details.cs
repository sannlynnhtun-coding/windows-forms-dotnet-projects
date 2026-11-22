using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Shared.EmploymentLookups;

namespace HumanResourceManagementSystem;

public partial class Leave_Details : Form
{
    private readonly IServiceProvider services;

    public Leave_Details() : this(AppServices.Provider)
    {
    }

    public Leave_Details(IServiceProvider services)
    {
        #region Initialize Leave Details

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void Leave_Details_Load(object sender, EventArgs e)
    {
        #region Apply operation changes

        LoadChoices();

        RefreshList();

        NewNumber();

        #endregion
    }

    private void LoadChoices()
    {
        #region Prepare result0

        var result0 = services.GetRequiredService<EmploymentLookupsGetEmployeeChoicesService>().GetEmployeeChoices(
            new());

        #endregion

        #region Process conditional steps

        if (result0.IsSuccess)
        {
            cmbemp.DataSource = result0.Data.Table;
            cmbemp.DisplayMember = "Emp_Id";
            cmbemp.ValueMember = "Emp_Id";
        }
        else
            MessageBox.Show(result0.Message);

        #endregion
    }

    private void groupBox1_Enter(object sender, EventArgs e)
    {
    }

    private void btnclear_Click(object sender, EventArgs e)
    {
        #region btnclear Click

        this.ClearInputFields();

        #endregion
    }

    private void btnclose_Click(object sender, EventArgs e)
    {
        #region btnclose Click

        Close();

        #endregion
    }
}
