using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using CafePointOfSaleSystem.Features.Sales.Checkout;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem;

public partial class PayForm : Form
{
    public delegate void PayedEvent();

    public event PayedEvent PayedEv;

    internal Func<bool> ConfirmSale;

    private readonly CheckoutTakeCafePaymentService takePayment;

    private decimal amountToPay;

    public PayForm() : this(AppServices.Provider.GetRequiredService<CheckoutTakeCafePaymentService>())
    {
    }

    public PayForm(CheckoutTakeCafePaymentService takePayment)
    {
        #region Initialize Pay Form

        this.takePayment = takePayment;

        InitializeComponent();

        #endregion
    }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public decimal AmountToPay
    {
        get => amountToPay;
        set
        {
            #region Configure amount to pay

            amountToPay = value;

            txtAmountToPay.Text = value.ToString("C");

            #endregion
        }
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        #region btn Ok Click

        var result = takePayment.TakeCafePayment(new(AmountToPay, txtPaymentAmount.Text));

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        if (!result.Data.IsPaid)
        {
            AmountToPay = result.Data.Remaining;

            txtPaymentAmount.Clear();

            return;
        }

        if (ConfirmSale?.Invoke() == false)
            return;

        MessageBox.Show("Change to give: " + result.Data.Change.ToString("C"));

        PayedEv?.Invoke();

        Close();

        #endregion
    }
}
