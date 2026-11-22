using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Shared.EmploymentLookups;

namespace HumanResourceManagementSystem;

public partial class DepartmentDetails : Form
{
    private readonly IServiceProvider services;

    public DepartmentDetails() : this(AppServices.Provider)
    {
    }

    public DepartmentDetails(IServiceProvider services)
    {
        #region Initialize Department Details

        this.services = services;

        InitializeComponent();

        #endregion
    }

    public static DepartmentDetails publicPostalCodes;

    private void DepartmentDetails_Load(object sender, EventArgs e)
    {
        #region Configure public postal codes

        publicPostalCodes = this;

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
            cmbfind.DataSource = result0.Data.Table;
            cmbfind.DisplayMember = "Dep_Name";
            cmbfind.ValueMember = "Dep_Name";
        }
        else
            MessageBox.Show(result0.Message);

        #endregion
    }

    private void btnclose_Click(object sender, EventArgs e)
    {
        #region btnclose Click

        Close();

        #endregion
    }

    private void btnclear_Click(object sender, EventArgs e)
    {
        #region btnclear Click

        this.ClearInputFields();

        #endregion
    }

    private void DepartmentDetails_Resize(object sender, EventArgs e)
    {
        #region Department Details Resize

        ControlBox = false;

        #endregion
    }
}
