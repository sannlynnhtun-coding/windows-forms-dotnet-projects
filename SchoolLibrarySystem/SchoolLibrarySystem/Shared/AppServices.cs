using SchoolLibrarySystem.Features.Reports.LibraryReports;
using SchoolLibrarySystem.Features.Home.Dashboard;
using SchoolLibrarySystem.Features.Circulation.OverdueSettlement;
using SchoolLibrarySystem.Features.Circulation.Returns;
using SchoolLibrarySystem.Features.Circulation.Borrowing;
using SchoolLibrarySystem.Features.People.Borrowers;
using SchoolLibrarySystem.Features.Administration.Users;
using SchoolLibrarySystem.Features.Catalog.Categories;
using SchoolLibrarySystem.Features.Catalog.Books;
using SchoolLibrarySystem.Features.Reports.ActivityLogs;
using SchoolLibrarySystem.Shared.LibraryLookups;
using SchoolLibrarySystem.Features.Security.SignIn;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace SchoolLibrarySystem.Shared;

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

        services.AddSingleton(
            new SchoolLibrarySystem.Features.People.Borrowers.BorrowerPhotos(
            System.IO.Path.Combine(
            AppContext.BaseDirectory,
            "BorrowerPhoto")));

        services.AddSingleton<SchoolLibrarySystem.Shared.IDatabaseConnections, SchoolLibrarySystem.Shared.DatabaseConnections>();

        services.AddGetBooksFeature();

        services.AddGetBookDetailsFeature();

        services.AddCategoriesScreen();

        services.AddGetCategoriesFeature();

        services.AddGetBorrowersFeature();

        services.AddGetBorrowerDetailsFeature();

        services.AddGetBookLoansFeature();

        services.AddGetReturnableLoansFeature();

        services.AddGetReturnedBooksFeature();

        services.AddGetLoanDetailsFeature();

        services.AddGetOverdueLoansFeature();

        services.AddGetLibraryUsersFeature();

        services.AddGetActivityLogsReportFeature();

        services.AddGetBookCatalogReportFeature();

        services.AddGetBookCopyCountReportFeature();

        services.AddGetBorrowedBooksReportFeature();

        services.AddGetReturnedBooksReportFeature();

        services.AddGetOverdueBooksReportFeature();

        services.AddGetBorrowingOptionsFeature();

        services.AddGetLoanOverdueDurationFeature();

        services.AddCreateBookFeature();

        services.AddUpdateBookFeature();

        services.AddDeleteBookFeature();

        services.AddCreateCategoryFeature();

        services.AddUpdateCategoryFeature();

        services.AddDeleteCategoryFeature();

        services.AddCreateLibraryUserFeature();

        services.AddUpdateLibraryUserFeature();

        services.AddDeleteLibraryUserFeature();

        services.AddCreateBorrowerFeature();

        services.AddUpdateBorrowerFeature();

        services.AddDeactivateBorrowerFeature();

        services.AddBorrowBookFeature();

        services.AddReturnBookFeature();

        services.AddSettleOverdueLoanFeature();

        services.AddCalculateOverdueFeeFeature();

        services.AddShowLibraryDashboardFeature();

        services.AddShowLibraryReportsFeature();

        services.AddAuthenticateUserFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
