using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using CafePointOfSaleSystem.Features.GetCategories;
using CafePointOfSaleSystem.Features.GetProducts;
using CafePointOfSaleSystem.Features.CreateProduct;
using CafePointOfSaleSystem.Features.CreateCategory;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem;

public partial class ViewProductsForm : Form
{
    public delegate void AddToViewProductsForm();

    public event AddToViewProductsForm AddProductsEvent;

    public event AddToViewProductsForm AddCategoryEvent;

    public event AddToViewProductsForm AddButtonsOnClosingViewProductsFormEvent;

    private readonly GetCategoriesService getCategories;

    private readonly GetProductsService getProducts;

    private readonly CreateProductService createProduct;

    private readonly CreateCategoryService createCategory;

    private byte[] dataProduct;

    private byte[] dataCategory;

    public ViewProductsForm() : this(
        AppServices.Provider.GetRequiredService<GetCategoriesService>(),
        AppServices.Provider.GetRequiredService<GetProductsService>(),
        AppServices.Provider.GetRequiredService<CreateProductService>(),
        AppServices.Provider.GetRequiredService<CreateCategoryService>())
    {
    }

    public ViewProductsForm(
        GetCategoriesService getCategories,
        GetProductsService getProducts,
        CreateProductService createProduct,
        CreateCategoryService createCategory)
    {
        #region Initialize View Products Form

        this.getCategories = getCategories;
        this.getProducts = getProducts;
        this.createProduct = createProduct;
        this.createCategory = createCategory;

        InitializeComponent();

        RefreshCategories();

        RefreshProducts();

        #endregion
    }

    private void RefreshProducts(int? categoryId = null)
    {
        #region Prepare result

        var result = getProducts.Execute(new(categoryId));

        #endregion

        #region Process conditional steps

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Configure data grid view1

        dataGridView1.DataSource = result.Data.Products.ToList();

        #endregion

        #region Process items

        foreach (string name in new[]
        {
            "Id",
            "CategoryId"
        }

        )
            if (dataGridView1.Columns[name] != null)
                dataGridView1.Columns[name].Visible = false;

        #endregion
    }

    private void btnViewAllProducts_Click(object sender, EventArgs e) => RefreshProducts();

    private void cmbFilterCategory_SelectionChangeCommitted(object sender, EventArgs e)
    {
        #region cmb Filter Category Selection Change Committed

        if (cmbFilterCategory.SelectedValue is int id)
            RefreshProducts(id);

        #endregion
    }

    private void btnUploadProductImage_Click(object sender, EventArgs e)
    {
        #region btn Upload Product Image Click

        if (openFileDialog1.ShowDialog() != DialogResult.OK)
            return;

        dataProduct = File.ReadAllBytes(openFileDialog1.FileName);

        PreviewImage(pbProductImage, dataProduct);

        #endregion
    }

    private void btnUIploadCategoryImage_Click(object sender, EventArgs e)
    {
        #region btn UIpload Category Image Click

        if (openFileDialog1.ShowDialog() != DialogResult.OK)
            return;

        dataCategory = File.ReadAllBytes(openFileDialog1.FileName);

        PreviewImage(pbCategoryImage, dataCategory);

        #endregion
    }

    private static void PreviewImage(PictureBox box, byte[] bytes)
    {
        #region Prepare stream

        using var stream = new MemoryStream(bytes);
        using var image = Image.FromStream(stream);
        var old = box.Image;

        #endregion

        #region Configure box

        box.Image = new Bitmap(image);

        old?.Dispose();

        box.SizeMode = PictureBoxSizeMode.StretchImage;

        #endregion
    }

    private void ViewProductsForm_FormClosed(object sender, FormClosedEventArgs e) => AddButtonsOnClosingViewProductsFormEvent?.Invoke();
}
