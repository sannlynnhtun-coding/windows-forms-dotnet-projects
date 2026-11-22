using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Shared.EmploymentLookups;

namespace HumanResourceManagementSystem;

public partial class Employee_Details : Form
{
    private readonly IServiceProvider services;

    public Employee_Details() : this(AppServices.Provider)
    {
    }

    public Employee_Details(IServiceProvider services)
    {
        #region Initialize Employee Details

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void Employee_Details_Load(object sender, EventArgs e)
    {
        #region Apply operation changes

        LoadChoices();

        RefreshList();

        #endregion
    }

    private void LoadChoices()
    {
        #region Prepare result0

        var result0 = services.GetRequiredService<EmploymentLookupsGetDepartmentChoicesService>().GetDepartmentChoices(
            new());

        #endregion

        #region Process conditional steps

        if (result0.IsSuccess)
        {
            cmb1.DataSource = result0.Data.Table;
            cmb1.DisplayMember = "Dep_Name";
            cmb1.ValueMember = "Dep_Id";
        }
        else
            MessageBox.Show(result0.Message);

        #endregion
    }

    private void label9_Click(object sender, EventArgs e)
    {
    }

    private void btnclear_Click(object sender, EventArgs e)
    {
        #region btnclear Click

        this.ClearInputFields();

        #endregion
    }

    private void btncloase_Click(object sender, EventArgs e)
    {
        #region btncloase Click

        Close();

        #endregion
    }
}
