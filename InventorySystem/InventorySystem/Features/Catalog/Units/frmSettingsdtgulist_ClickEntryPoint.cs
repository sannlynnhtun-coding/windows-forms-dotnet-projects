using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;

namespace InventorySystem;

public partial class frmSettings
{

    private string unitid = "";

    private void dtgulist_Click(object sender, EventArgs e)
    {
        #region dtgulist Click

        var r = dtgulist.CurrentRow;

        if (r is null)
            return;

        unitid = Convert.ToString(r.Cells[0].Value);

        txtunit.Text = Convert.ToString(r.Cells[1].Value);

        #endregion
    }

}
