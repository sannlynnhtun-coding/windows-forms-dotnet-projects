using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Administration.Companies;

namespace RealEstateManagementSystem;

public partial class SELECTCOMPANY : Form
{
    private readonly IServiceProvider services;

    public SELECTCOMPANY() : this(AppServices.Provider)
    {
    }

    public SELECTCOMPANY(IServiceProvider services)
    {
        #region Initialize SELECTCOMPANY

        this.services = services;

        InitializeComponent();

        #endregion
    }

    protected override void OnShown(EventArgs e)
    {
        #region On shown

        base.OnShown(e);

        load();

        #endregion
    }

    public void load()
    {
        #region Prepare result

        var result = services.GetRequiredService<CompaniesGetCompaniesService>().GetCompanies(new());

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            dgvselectcompany.LoadRows(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }

    private void btn_new_Click(object sender, EventArgs e)
    {
        #region btn new Click

        services.GetRequiredService<COMPANY>().Show();

        Hide();

        #endregion
    }

    private void OpenCompany()
    {
        #region Validate input

        if (dgvselectcompany.CurrentRow is null)
            return;

        #endregion

        #region Prepare row

        var row = dgvselectcompany.CurrentRow;
        var login = services.GetRequiredService<Login>();

        #endregion

        #region Configure login.lblpath

        login.lblpath.Text = Convert.ToString(row.Cells[3].Value);

        login.lblcompanyname.Text = Convert.ToString(row.Cells[1].Value);

        login.Show();

        Hide();

        #endregion
    }

    private void dgvselectcompany_MouseClick(object sender, MouseEventArgs e) => OpenCompany();

    private void btn_Backup_Click(object sender, EventArgs e) => OpenCompany();

    private void button1_Click(object sender, EventArgs e)
    {
    }
}
