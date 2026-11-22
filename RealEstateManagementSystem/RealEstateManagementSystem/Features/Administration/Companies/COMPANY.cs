using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem;

public partial class COMPANY : Form
{
    private readonly IServiceProvider services;

    public COMPANY() : this(AppServices.Provider)
    {
    }

    public COMPANY(IServiceProvider services)
    {
        #region Initialize COMPANY

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void Reset()
    {
        #region Clear

        this.ClearInputFields();

        btn_save.Enabled = true;

        btn_update.Enabled = false;

        btn_delete.Enabled = false;

        #endregion
    }

    private void btn_new_Click(object sender, EventArgs e) => Reset();

    private void btn_close_Click(object sender, EventArgs e)
    {
        #region btn close Click

        services.GetRequiredService<SELECTCOMPANY>().Show();

        Close();

        #endregion
    }

    private void btn_delete_Click(object sender, EventArgs e)
    {
    }
}
