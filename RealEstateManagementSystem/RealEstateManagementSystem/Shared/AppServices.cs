using RealEstateManagementSystem.Features.ShowOPTICALSALEScreen;
using RealEstateManagementSystem.Features.ShowOPTICALPURCHASEScreen;
using RealEstateManagementSystem.Features.ShowEstateDashboard;
using RealEstateManagementSystem.Features.ShowGlassPurchaseScreen;
using RealEstateManagementSystem.Features.ShowEstateReportPreview;
using RealEstateManagementSystem.Features.ShowELECTRICINVOICEScreen;
using RealEstateManagementSystem.Features.GetUnpaidPlotInstallments;
using RealEstateManagementSystem.Features.CreateServiceCall;
using RealEstateManagementSystem.Features.UpdateServiceCall;
using RealEstateManagementSystem.Features.DeleteServiceCall;
using RealEstateManagementSystem.Features.CalculatePlotSale;
using RealEstateManagementSystem.Features.AddPlotInstallment;
using RealEstateManagementSystem.Features.CreatePlotSale;
using RealEstateManagementSystem.Features.UpdatePlotSale;
using RealEstateManagementSystem.Features.GetPlotInstallmentBalance;
using RealEstateManagementSystem.Features.RecordPlotReceipt;
using RealEstateManagementSystem.Features.UpdatePlotReceipt;
using RealEstateManagementSystem.Features.CalculateInvoiceLine;
using RealEstateManagementSystem.Features.CalculateInvoiceTotals;
using RealEstateManagementSystem.Features.CreatePurchaseInvoice;
using RealEstateManagementSystem.Features.CreateSaleInvoice;
using RealEstateManagementSystem.Features.CheckApplicationLicense;
using RealEstateManagementSystem.Features.GetCompanies;
using RealEstateManagementSystem.Features.CreateCompany;
using RealEstateManagementSystem.Features.UpdateCompany;
using RealEstateManagementSystem.Features.BackupCompanyDatabase;
using RealEstateManagementSystem.Features.GetPlotSales;
using RealEstateManagementSystem.Features.GetPlotReceipts;
using RealEstateManagementSystem.Features.GetServiceCallsReport;
using RealEstateManagementSystem.Features.GetNextQuickPaymentNumber;
using RealEstateManagementSystem.Features.RecordQuickPayment;
using RealEstateManagementSystem.Features.GetNextQuickReceiptNumber;
using RealEstateManagementSystem.Features.RecordQuickReceipt;
using RealEstateManagementSystem.Features.GetQuickReceiptReport;
using RealEstateManagementSystem.Features.GetSaleInvoiceReport;
using RealEstateManagementSystem.Features.GetPlotSaleReport;
using RealEstateManagementSystem.Features.GetPlotReceiptReport;
using RealEstateManagementSystem.Features.GetEstateItems;
using RealEstateManagementSystem.Features.GetEstateItemDetails;
using RealEstateManagementSystem.Features.GetEstateCustomers;
using RealEstateManagementSystem.Features.GetEstateAccountDetails;
using RealEstateManagementSystem.Features.GetEstateCustomerDetails;
using RealEstateManagementSystem.Features.GetInvoiceItem;
using RealEstateManagementSystem.Features.GetPlotChoices;
using RealEstateManagementSystem.Features.GetPlotInstallments;
using RealEstateManagementSystem.Features.GetEstateStock;
using RealEstateManagementSystem.Features.GetPlotLedger;
using RealEstateManagementSystem.Features.GetAccountLedger;
using RealEstateManagementSystem.Features.GetEstateLookups;
using RealEstateManagementSystem.Features.GetNextEstateItemNumber;
using RealEstateManagementSystem.Features.GetNextPlotSaleNumber;
using RealEstateManagementSystem.Features.GetNextPlotReceiptNumber;
using RealEstateManagementSystem.Features.GetNextPurchaseInvoiceNumber;
using RealEstateManagementSystem.Features.GetNextSaleInvoiceNumber;
using RealEstateManagementSystem.Features.GetNextServiceCallNumber;
using RealEstateManagementSystem.Features.CreateEstateItem;
using RealEstateManagementSystem.Features.UpdateEstateItem;
using RealEstateManagementSystem.Features.DeleteEstateItem;
using RealEstateManagementSystem.Features.CreateGroup;
using RealEstateManagementSystem.Features.UpdateGroup;
using RealEstateManagementSystem.Features.DeleteGroup;
using RealEstateManagementSystem.Features.GetGroupEditor;
using RealEstateManagementSystem.Features.CreateProductCompany;
using RealEstateManagementSystem.Features.UpdateProductCompany;
using RealEstateManagementSystem.Features.DeleteProductCompany;
using RealEstateManagementSystem.Features.GetProductCompanyEditor;
using RealEstateManagementSystem.Features.CreateUnit;
using RealEstateManagementSystem.Features.UpdateUnit;
using RealEstateManagementSystem.Features.DeleteUnit;
using RealEstateManagementSystem.Features.GetUnitEditor;
using RealEstateManagementSystem.Features.CreateTax;
using RealEstateManagementSystem.Features.UpdateTax;
using RealEstateManagementSystem.Features.DeleteTax;
using RealEstateManagementSystem.Features.GetTaxEditor;
using RealEstateManagementSystem.Features.CreateCustomer;
using RealEstateManagementSystem.Features.UpdateCustomer;
using RealEstateManagementSystem.Features.GetCustomerEditor;
using RealEstateManagementSystem.Features.CreateSupplier;
using RealEstateManagementSystem.Features.UpdateSupplier;
using RealEstateManagementSystem.Features.DeleteSupplier;
using RealEstateManagementSystem.Features.GetSupplierEditor;
using RealEstateManagementSystem.Features.CreateCustomerAccount;
using RealEstateManagementSystem.Features.UpdateCustomerAccount;
using RealEstateManagementSystem.Features.DeleteCustomerAccount;
using RealEstateManagementSystem.Features.GetCustomerAccountEditor;
using RealEstateManagementSystem.Features.AuthenticateUser;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace RealEstateManagementSystem.Shared;

internal static class AppServices
{
    private static readonly Lazy<ServiceProvider> provider = new(CreateProvider);

    internal static ServiceProvider Provider => provider.Value;

    private static ServiceProvider CreateProvider()
    {
        #region Prepare operation data

        var services = new ServiceCollection();

        #endregion

        #region Apply operation changes

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        services.AddSingleton(new CompanyFiles(System.IO.Path.Combine(AppContext.BaseDirectory, "Data")));

        services.AddSingleton<RealEstateManagementSystem.Shared.IDatabaseConnections, RealEstateManagementSystem.Shared.DatabaseConnections>();

        services.AddCreateGroupFeature();

        services.AddUpdateGroupFeature();

        services.AddDeleteGroupFeature();

        services.AddGetGroupEditorFeature();

        services.AddCreateProductCompanyFeature();

        services.AddUpdateProductCompanyFeature();

        services.AddDeleteProductCompanyFeature();

        services.AddGetProductCompanyEditorFeature();

        services.AddCreateUnitFeature();

        services.AddUpdateUnitFeature();

        services.AddDeleteUnitFeature();

        services.AddGetUnitEditorFeature();

        services.AddCreateTaxFeature();

        services.AddUpdateTaxFeature();

        services.AddDeleteTaxFeature();

        services.AddGetTaxEditorFeature();

        services.AddCreateCustomerFeature();

        services.AddUpdateCustomerFeature();

        services.AddGetCustomerEditorFeature();

        services.AddCreateSupplierFeature();

        services.AddUpdateSupplierFeature();

        services.AddDeleteSupplierFeature();

        services.AddGetSupplierEditorFeature();

        services.AddCreateCustomerAccountFeature();

        services.AddUpdateCustomerAccountFeature();

        services.AddDeleteCustomerAccountFeature();

        services.AddGetCustomerAccountEditorFeature();

        services.AddGetEstateItemsFeature();

        services.AddGetEstateItemDetailsFeature();

        services.AddGetEstateCustomersFeature();

        services.AddGetEstateAccountDetailsFeature();

        services.AddGetEstateCustomerDetailsFeature();

        services.AddGetInvoiceItemFeature();

        services.AddGetPlotChoicesFeature();

        services.AddGetPlotInstallmentsFeature();

        services.AddGetEstateStockFeature();

        services.AddGetPlotLedgerFeature();

        services.AddGetAccountLedgerFeature();

        services.AddGetEstateLookupsFeature();

        services.AddGetNextEstateItemNumberFeature();

        services.AddGetNextPlotSaleNumberFeature();

        services.AddGetNextPlotReceiptNumberFeature();

        services.AddGetNextPurchaseInvoiceNumberFeature();

        services.AddGetNextSaleInvoiceNumberFeature();

        services.AddGetNextServiceCallNumberFeature();

        services.AddCreateEstateItemFeature();

        services.AddUpdateEstateItemFeature();

        services.AddDeleteEstateItemFeature();

        services.AddGetPlotSalesFeature();

        services.AddGetPlotReceiptsFeature();

        services.AddGetServiceCallsReportFeature();

        services.AddGetNextQuickPaymentNumberFeature();

        services.AddRecordQuickPaymentFeature();

        services.AddGetNextQuickReceiptNumberFeature();

        services.AddRecordQuickReceiptFeature();

        services.AddGetQuickReceiptReportFeature();

        services.AddGetSaleInvoiceReportFeature();

        services.AddGetPlotSaleReportFeature();

        services.AddGetPlotReceiptReportFeature();

        services.AddCheckApplicationLicenseFeature();

        services.AddGetCompaniesFeature();

        services.AddCreateCompanyFeature();

        services.AddUpdateCompanyFeature();

        services.AddBackupCompanyDatabaseFeature();

        services.AddCalculateInvoiceLineFeature();

        services.AddCalculateInvoiceTotalsFeature();

        services.AddCreatePurchaseInvoiceFeature();

        services.AddCreateSaleInvoiceFeature();

        services.AddCalculatePlotSaleFeature();

        services.AddAddPlotInstallmentFeature();

        services.AddCreatePlotSaleFeature();

        services.AddUpdatePlotSaleFeature();

        services.AddGetPlotInstallmentBalanceFeature();

        services.AddRecordPlotReceiptFeature();

        services.AddUpdatePlotReceiptFeature();

        services.AddCreateServiceCallFeature();

        services.AddUpdateServiceCallFeature();

        services.AddDeleteServiceCallFeature();

        services.AddGetUnpaidPlotInstallmentsFeature();

        services.AddShowELECTRICINVOICEScreenFeature();

        services.AddShowEstateReportPreviewFeature();

        services.AddShowGlassPurchaseScreenFeature();

        services.AddShowEstateDashboardFeature();

        services.AddShowOPTICALPURCHASEScreenFeature();

        services.AddShowOPTICALSALEScreenFeature();

        services.AddAuthenticateUserFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
