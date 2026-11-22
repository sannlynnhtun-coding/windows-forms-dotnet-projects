using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using CafePointOfSaleSystem.Features.GetCategories;
using CafePointOfSaleSystem.Features.GetProducts;
using CafePointOfSaleSystem.Features.RecordCafeSale;
using CafePointOfSaleSystem.Features.AddCartItem;
using CafePointOfSaleSystem.Features.RemoveCartItem;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem;

public partial class Form1 : Form
{
    private readonly GetCategoriesService getCategories;

    private readonly GetProductsService getProducts;

    private readonly RecordCafeSaleService recordSale;

    private readonly AddCartItemService addCartItem;

    private readonly RemoveCartItemService removeCartItem;

    private readonly CafeCart cart = new();

    public Form1() : this(
        AppServices.Provider.GetRequiredService<GetCategoriesService>(),
        AppServices.Provider.GetRequiredService<GetProductsService>(),
        AppServices.Provider.GetRequiredService<RecordCafeSaleService>(),
        AppServices.Provider.GetRequiredService<Func<CafeCart, AddCartItemService>>(),
        AppServices.Provider.GetRequiredService<Func<CafeCart, RemoveCartItemService>>())
    {
    }

    public Form1(
        GetCategoriesService getCategories,
        GetProductsService getProducts,
        RecordCafeSaleService recordSale,
        Func<CafeCart, AddCartItemService> addCartItem,
        Func<CafeCart, RemoveCartItemService> removeCartItem)
    {
        #region Initialize Form1

        this.getCategories = getCategories;
        this.getProducts = getProducts;
        this.recordSale = recordSale;
        this.addCartItem = addCartItem(cart);
        this.removeCartItem = removeCartItem(cart);

        InitializeComponent();

        lbProductsToBuy.DataSource = cart.Items;

        AddButtons();

        #endregion
    }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public decimal Total => cart.Total;

    private static Button MakeButton(string text, byte[] image)
    {
        #region Prepare button

        var button = new Button
        {
            Text = text,
            Size = new Size(100, 100),
            ForeColor = Color.White
        };

        #endregion

        #region Process conditional steps

        if (image != null && image.Length != 0)
        {
            using var stream = new MemoryStream(image);
            using var original = Image.FromStream(stream);

            button.Image = new Bitmap(original, button.Size);
        }

        #endregion

        #region Return operation result

        return button;

        #endregion
    }

    private static void ClearButtons(FlowLayoutPanel panel)
    {
        #region Clear Buttons

        foreach (Control control in panel.Controls.Cast<Control>().ToArray())
        {
            if (control is Button button)
                button.Image?.Dispose();

            panel.Controls.Remove(control);

            control.Dispose();
        }

        #endregion
    }

    private void lbProductsToBuy_Format(object sender, ListControlConvertEventArgs e)
    {
        #region lb Products To Buy Format

        if (e.ListItem is CafeCartLine line)
            e.Value = line.Name.PadRight(45) + line.Price.ToString("C");

        #endregion
    }

    private void lbProductsToBuy_SelectedIndexChanged(object sender, EventArgs e)
    {
        #region lb Products To Buy Selected Index Changed

        if (lbProductsToBuy.SelectedItem is CafeCartLine line)
            txtDisplay.Text = line.Name;

        #endregion
    }

    private void btnViewProducts_Click(object sender, EventArgs e)
    {
        #region btn View Products Click

        var view = AppServices.Provider.GetRequiredService<ViewProductsForm>();

        view.AddButtonsOnClosingViewProductsFormEvent += AddButtons;

        view.Show();

        #endregion
    }

    private void btnPay_Click(object sender, EventArgs e)
    {
        #region btn Pay Click

        if (Total == 0)
        {
            MessageBox.Show("Nothing to pay!");

            return;
        }

        using var payment = AppServices.Provider.GetRequiredService<PayForm>();

        payment.AmountToPay = Total;
        payment.ConfirmSale = RecordCurrentSale;

        payment.ShowDialog(this);

        #endregion
    }

    private void Print()
    {
        #region Prepare document

        using var document = new PrintDocument();
        using var dialog = new PrintDialog
        {
            Document = document
        };

        #endregion

        #region Configure document

        document.PrintPage += pDocument_PrintPage;

        #endregion

        #region Process conditional steps

        if (dialog.ShowDialog() == DialogResult.OK)
            document.Print();

        #endregion
    }

    private void pDocument_PrintPage(object sender, PrintPageEventArgs e)
    {
        #region p Document Print Page

        using var welcome = new Font("Courier New", 18);
        using var products = new Font("Courier New", 12);
        using var brush = new SolidBrush(Color.DarkGray);

        e.Graphics.DrawString("Welcome to the New Caffe", welcome, brush, 10, 10);

        e.Graphics.DrawString(lblHello.Text, products, brush, 10, 40);

        int y = 80;

        foreach (var line in cart.Items)
        {
            e.Graphics.DrawString(line.Name.PadRight(30) + line.Price.ToString("C"), products, brush, 10, y);

            y += 20;
        }

        e.Graphics.DrawString("Total:".PadRight(30) + Total.ToString("C"), products, brush, 10, y + 40);

        #endregion
    }
}
