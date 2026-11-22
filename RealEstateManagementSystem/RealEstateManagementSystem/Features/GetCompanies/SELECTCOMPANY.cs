using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.GetCompanies;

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
        #region On Shown

        base.OnShown(e);

        load();

        #endregion
    }

    public void load()
    {
        #region Load

        var result = services.GetRequiredService<GetCompaniesService>().Execute(new());

        if (result.IsSuccess)
            FormUi.Rows(dgvselectcompany, result.Data.Table);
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

        #region Prepare operation data

        var row = dgvselectcompany.CurrentRow;
        var login = services.GetRequiredService<Login>();

        #endregion

        #region Apply operation changes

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
