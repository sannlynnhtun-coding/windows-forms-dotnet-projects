using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.GetInvoiceItem;

namespace RealEstateManagementSystem;

public partial class SALESINVOICEcs
{
    private void LoadSelectedItem()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<GetInvoiceItemService>().Execute(new(lblpath.Text, cmbitemname.Text));

        #endregion

        #region Process conditional steps

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Prepare operation data

        var row = result.Data.Table.Rows[0];

        #endregion

        #region Apply operation changes

        txtitemno.Text = Convert.ToString(row["ITEMID"]);

        txtunit.Text = Convert.ToString(row["UNITNAME"]);

        lblunitid.Text = Convert.ToString(row["UNITID"]);

        txtprice.Text = Convert.ToString(row["SALERATE"]);

        txtmrp.Text = Convert.ToString(row["MRP"]);

        lblTaxid.Text = Convert.ToString(row["TAXID"]);

        txttaxname.Text = Convert.ToString(row["TAXNAME"]);

        taxPercent = row["TAXPER"] == DBNull.Value ? "0" : Convert.ToString(row["TAXPER"]);

        #endregion
    }
}
