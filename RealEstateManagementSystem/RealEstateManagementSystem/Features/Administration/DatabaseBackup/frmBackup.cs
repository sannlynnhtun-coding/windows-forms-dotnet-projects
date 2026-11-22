using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Administration.DatabaseBackup;

namespace RealEstateManagementSystem;

public partial class frmBackup : Form
{
    private readonly IServiceProvider services;

    public frmBackup() : this(AppServices.Provider)
    {
    }

    public frmBackup(IServiceProvider services)
    {
        #region Initialize frm Backup

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void btnBackup_Click(object sender, EventArgs e)
    {
        #region btn Backup Click

        var drives = new List<string>();

        if (checkBox1.Checked)
            drives.Add("E");

        if (checkBox2.Checked)
            drives.Add("F");

        if (checkBox3.Checked)
            drives.Add("G");

        if (checkBox4.Checked)
            drives.Add("H");

        if (checkBox5.Checked)
            drives.Add("I");

        if (checkBox6.Checked)
            drives.Add("J");

        var result = services.GetRequiredService<DatabaseBackupBackupCompanyDatabaseService>().BackupCompanyDatabase(
            new(
            lblpath.Text,
            lblcompanyname.Text,
            drives));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            Close();

        #endregion
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
    }
}
