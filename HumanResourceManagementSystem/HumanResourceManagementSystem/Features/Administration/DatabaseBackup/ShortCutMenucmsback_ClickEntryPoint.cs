using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.Home.Dashboard;
using HumanResourceManagementSystem.Features.Administration.DatabaseBackup;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace HumanResourceManagementSystem;

public partial class ShortCutMenu
{

    private void cmsback_Click(object sender, EventArgs e)
    {
        #region cmsback Click

        var result = services.GetRequiredService<DatabaseBackupBackupDatabaseService>().BackupDatabase(
            new(
            @"E:\BackupSqlDataBase"));

        MessageBox.Show(result.Message);

        #endregion
    }

}
