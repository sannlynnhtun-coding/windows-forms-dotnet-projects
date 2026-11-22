using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.CalculateInvoiceLine;

namespace RealEstateManagementSystem;

public partial class SALESINVOICEcs
{
    private void RecalculateLine()
    {
        #region Validate input

        if (rendering)
            return;

        #endregion

        #region Prepare operation data

        var result = services.GetRequiredService<CalculateInvoiceLineService>().Execute(
            new(
            txtqty.Text,
            txtprice.Text,
            taxPercent,
            txtdiscper.Text.IsNullOrEmpty() ? "0" : txtdiscper.Text));

        #endregion

        #region Validate input

        if (result.IsError)
            return;

        #endregion

        #region Apply operation changes

        rendering = true;

        txtBasicAmount.Text = result.Data.Basic.ToString();

        txttax.Text = result.Data.Tax.ToString();

        txtNetAmount.Text = result.Data.Net.ToString();

        txtdiscount.Text = result.Data.Discount.ToString();

        txtamount.Text = result.Data.Amount.ToString();

        rendering = false;

        #endregion
    }

    private void AddLine()
    {
        #region Apply operation changes

        int.TryParse(txtitemno.Text, out int id);

        #endregion

        #region Process conditional steps

        if (id <= 0)
        {
            MessageBox.Show("Select an item.");

            return;
        }

        #endregion

        #region Prepare operation data

        var result = services.GetRequiredService<CalculateInvoiceLineService>().Execute(
            new(
            txtqty.Text,
            txtprice.Text,
            taxPercent,
            txtdiscper.Text.IsNullOrEmpty() ? "0" : txtdiscper.Text));

        #endregion

        #region Process conditional steps

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Prepare operation data

        var amount = result.Data;

        #endregion

        #region Apply operation changes

        draft.Add(
            new(
            id,
            cmbitemname.Text,
            txtSerialNo.Text,
            txtModelNo.Text,
            txtqty.Text,
            txtprice.Text,
            taxPercent,
            txtdiscper.Text,
            amount.Basic,
            amount.Tax,
            amount.Net,
            amount.Discount,
            amount.Amount));

        GetData();

        cmbitemname.Text = "";

        txtitemno.Clear();

        txtSerialNo.Clear();

        txtModelNo.Clear();

        txtqty.Text = "1";

        txtprice.Clear();

        txtdiscper.Text = "0";

        txtitemno.Focus();

        #endregion
    }
}
