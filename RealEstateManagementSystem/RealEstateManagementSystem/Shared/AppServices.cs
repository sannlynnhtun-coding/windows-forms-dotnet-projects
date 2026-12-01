using RealEstateManagementSystem.Features.Sales.OpticalSales;
using RealEstateManagementSystem.Features.Purchasing.OpticalPurchases;
using RealEstateManagementSystem.Features.Home.Dashboard;
using RealEstateManagementSystem.Features.Purchasing.GlassPurchases;
using RealEstateManagementSystem.Shared.ReportPresentation;
using RealEstateManagementSystem.Features.Sales.ElectricInvoices;
using RealEstateManagementSystem.Features.Plots.PlotReceipts;
using RealEstateManagementSystem.Features.Service.ServiceCalls;
using RealEstateManagementSystem.Features.Plots.PlotSales;
using RealEstateManagementSystem.Shared.InvoiceCalculations;
using RealEstateManagementSystem.Features.Purchasing.PurchaseInvoices;
using RealEstateManagementSystem.Features.Sales.SaleInvoices;
using RealEstateManagementSystem.Features.Security.SignIn;
using RealEstateManagementSystem.Features.Administration.Companies;
using RealEstateManagementSystem.Features.Administration.DatabaseBackup;
using RealEstateManagementSystem.Features.Reports.ServiceCallReports;
using RealEstateManagementSystem.Features.Accounts.QuickPayments;
using RealEstateManagementSystem.Features.Accounts.QuickReceipts;
using RealEstateManagementSystem.Features.Catalog.Items;
using RealEstateManagementSystem.Shared.PlotLookups;
using RealEstateManagementSystem.Shared.AccountLookups;
using RealEstateManagementSystem.Shared.CatalogLookups;
using RealEstateManagementSystem.Features.Stock.StockBalances;
using RealEstateManagementSystem.Features.Plots.PlotLedger;
using RealEstateManagementSystem.Features.Accounts.AccountLedger;
using RealEstateManagementSystem.Features.Catalog.Groups;
using RealEstateManagementSystem.Features.Catalog.ProductCompanies;
using RealEstateManagementSystem.Features.Catalog.Units;
using RealEstateManagementSystem.Features.Catalog.Taxes;
using RealEstateManagementSystem.Features.People.Customers;
using RealEstateManagementSystem.Features.Accounts.Suppliers;
using RealEstateManagementSystem.Features.Accounts.CustomerAccounts;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace RealEstateManagementSystem.Shared;

internal static class AppServices
{
    private static readonly Lazy<ServiceProvider> provider = new(CreateProvider);

    internal static ServiceProvider Provider => provider.Value;

    private static ServiceProvider CreateProvider()
    {
        #region Prepare services

        var services = new ServiceCollection();

        #endregion

        #region Add singleton

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        var dataDirectory = Environment.GetEnvironmentVariable("REAL_ESTATE_DATA_DIRECTORY")
            ?? System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "RealEstateManagementSystem");

        services.AddSingleton(new CompanyFiles(dataDirectory));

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
