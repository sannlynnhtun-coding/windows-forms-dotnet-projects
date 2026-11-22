# Reuse Register

**Created**: 2026-11-23

Evidence: [workflow ownership inventory](../../architecture/workflow-ownership.json), [migration status](../../architecture/migration-status.json), [repository setup and validation notes](../../README.md), and the source reads identified below. Inventory evidence establishes workflow ownership and action presence, not end-to-end delivery. No application is classified as fully reusable or accepted in this specification.

All listed mappings are **Partially reusable**. Every unmapped matrix title is **New**. Preserve all 13 original applications, names, resources, providers and layouts. BillingSystem and PizzaOrderingSystem remain available but are not counted toward a title: bill calculation and pizza payment alone do not satisfy the supplied application scopes. No project renaming or merging is authorized by this register.

## R1

- **Titles**: 4.
- **Existing applications**: CafePointOfSaleSystem.
- **Candidate workflows**: Checkout, Products, CatalogLookups.
- **Evidence**: CheckoutRecordCafeSaleService.cs was read: transaction and product validation exist, but persisted lines contain product IDs only.
- **Gaps / verification required**: Verify quantity/price fidelity, receipt totals, dated daily revenue/count dashboard, sample setup, and failure/retry scenarios.
- **Delivery status**: Planned; no runtime acceptance asserted.

Ownership source: [CafePointOfSaleSystem project](../../CafePointOfSaleSystem/CafePointOfSaleSystem/CafePointOfSaleSystem.csproj); candidate action identifiers: AddCartItem, CreateCategory, CreateProduct, GetCategories, GetProducts, RecordCafeSale, RemoveCartItem, ShowCafeSaleScreen, TakeCafePayment.

## R2

- **Titles**: 5.
- **Existing applications**: BakeryInventorySystem.
- **Candidate workflows**: Products, StockReceipts, StockIssues, InventoryReports.
- **Evidence**: Ownership inventory records product CRUD, receiving, issuing, cancellation, and reports.
- **Gaps / verification required**: Add or demonstrate retail sales, payment/receipt and daily sales summary; distinguish production receipts from sales and verify stock reconciliation.
- **Delivery status**: Planned; no runtime acceptance asserted.

Ownership source: [BakeryInventorySystem project](../../BakeryInventorySystem/BakeryInventorySystem/BakeryInventorySystem.csproj); candidate action identifiers: CancelStockIssue, CancelStockReceipt, CreateProduct, DeleteProduct, GetNextProductNumber, GetProductCatalogReport, GetProducts, GetStockIssueReport, GetStockIssues, GetStockReceiptReport, GetStockReceipts, IssueStock, ReceiveStock, ShowBakeryInventoryReports, UpdateProduct.

## R3

- **Titles**: 6, 7, 14.
- **Existing applications**: InventorySystem.
- **Candidate workflows**: Items, StockIssues, StockReturns, InventoryReports.
- **Evidence**: Ownership inventory records receiving, issuing, return history, categories, and units.
- **Gaps / verification required**: Title 6 needs unique serial tracking; title 7 needs bin balances and atomic bin transfers; title 14 needs reorder thresholds and low-stock review. Existing schema must be preserved; any necessary schema addition requires an explicit later request rather than being assumed authorized.
- **Delivery status**: Planned; no runtime acceptance asserted.

Ownership source: [InventorySystem project](../../InventorySystem/InventorySystem/InventorySystem.csproj); candidate action identifiers: DeleteItem, GetAvailableStock, GetCustomerDetails, GetCustomers, GetInventoryReport, GetItemCatalogReport, GetItemDetails, GetItems, GetReturnCustomer, GetReturnTransactions, GetReturnableStock, GetReturnedStockReport, GetStockInReport, GetStockOutReport, IssueStock, ReceiveStock, ReturnStock, ShowInventoryReports, UpdateItem.

## R4

- **Titles**: 21, 22.
- **Existing applications**: EnrollmentSystem.
- **Candidate workflows**: StudentRecords, StudentEnrollment, AcademicYears, Levels, Sections, Subjects.
- **Evidence**: Ownership inventory records student CRUD, enrollment, academic lookups, and student/subject reports.
- **Gaps / verification required**: Demonstrate title 21 class rosters and duplicate enrollment prevention; title 22 requires a bounded applicant-to-admitted flow and unique references. Verify required fields and sample-data setup.
- **Delivery status**: Planned; no runtime acceptance asserted.

Ownership source: [EnrollmentSystem project](../../EnrollmentSystem/EnrollmentSystem/EnrollmentSystem.csproj); candidate action identifiers: CalculateStudentAge, CreateAcademicYear, CreateLevel, CreateSection, CreateStudent, CreateSubject, DeleteAcademicYear, DeleteLevel, DeleteSection, DeleteStudent, DeleteSubject, EnrollStudent, GetEnrolledStudents, GetEnrolledSubjectsReport, GetEnrollmentStudent, GetLevelSubjects, GetNextStudentNumber, GetSections, GetStudentDetails, GetSubjectDetails, GetSubjects, UpdateAcademicYear, UpdateLevel, UpdateSection, UpdateStudent, UpdateSubject.

## R5

- **Titles**: 24.
- **Existing applications**: SchoolLibrarySystem, LibraryManagementSystem.
- **Candidate workflows**: Books, Borrowers, Borrowing, Returns, OverdueSettlement, LibraryReports.
- **Evidence**: SchoolLibrarySystem BorrowingBorrowBookService.cs was read: active borrower check, conditional copy availability update, due-date policy, and serializable transaction exist. Both applications have lending workflows in the inventory.
- **Gaps / verification required**: Use SchoolLibrarySystem as primary title-24 mapping and retain LibraryManagementSystem as an existing alternative. Verify issue-return-overdue scenario, sample data, report prerequisites, persistence, and failures; source inspection is not runtime acceptance.
- **Delivery status**: Planned; no runtime acceptance asserted.

Ownership source: [SchoolLibrarySystem project](../../SchoolLibrarySystem/SchoolLibrarySystem/SchoolLibrarySystem.csproj); candidate action identifiers: BorrowBook, CalculateOverdueFee, CreateBook, CreateBorrower, DeactivateBorrower, DeleteBook, GetBookCatalogReport, GetBookCopyCountReport, GetBookLoans, GetBooks, GetBorrowedBooksReport, GetBorrowers, GetBorrowingOptions, GetLoanDetails, GetLoanOverdueDuration, GetOverdueBooksReport, GetOverdueLoans, GetReturnableLoans, GetReturnedBooks, GetReturnedBooksReport, ReturnBook, SettleOverdueLoan, ShowLibraryReports, UpdateBook, UpdateBorrower.
Ownership source: [LibraryManagementSystem project](../../LibraryManagementSystem/LibraryManagementSystem/LibraryManagementSystem.csproj); candidate action identifiers: BorrowBook, CalculateOverdueFee, CreateBook, CreateBorrower, DeactivateBorrower, DeleteBook, GetBookCatalogReport, GetBookCopyCountReport, GetBookLoans, GetBooks, GetBorrowedBooksReport, GetBorrowers, GetBorrowingOptions, GetLoanDetails, GetLoanOverdueDuration, GetOverdueBooksReport, GetOverdueLoans, GetReturnableLoans, GetReturnedBooks, GetReturnedBooksReport, ReturnBook, SettleOverdueLoan, ShowLibraryReports, UpdateBook, UpdateBorrower.

## R6

- **Titles**: 40, 52, 66.
- **Existing applications**: RealEstateManagementSystem.
- **Candidate workflows**: PlotSales, PlotReceipts, CustomerAccounts, AccountLedger, Items, OpticalSales, OpticalPurchases.
- **Evidence**: Ownership inventory shows plot/installment accounting and general item/invoice operations. OpticalSales and OpticalPurchases expose Show...Screen actions only; these do not establish optical business capability.
- **Gaps / verification required**: Title 40 requires actual supplied optical prescription, frame sale and stock behavior; title 52 requires property listing, filtering, availability and inquiries, beyond plot sales; title 66 requires balanced journals and a trial balance, beyond an account ledger. Treat each as a separate owned workflow. Preserve existing schema and explicitly resolve any required additions during later planning.
- **Delivery status**: Planned; no runtime acceptance asserted.

Ownership source: [RealEstateManagementSystem project](../../RealEstateManagementSystem/RealEstateManagementSystem/RealEstateManagementSystem.csproj); candidate action identifiers: AddPlotInstallment, CalculatePlotSale, CreateCustomerAccount, CreateEstateItem, CreatePlotSale, DeleteCustomerAccount, DeleteEstateItem, GetAccountLedger, GetCustomerAccountEditor, GetEstateItemDetails, GetEstateItems, GetNextEstateItemNumber, GetNextPlotReceiptNumber, GetNextPlotSaleNumber, GetPlotInstallmentBalance, GetPlotInstallments, GetPlotReceiptReport, GetPlotReceipts, GetPlotSaleReport, GetPlotSales, GetUnpaidPlotInstallments, RecordPlotReceipt, ShowOPTICALPURCHASEScreen, ShowOPTICALSALEScreen, UpdateCustomerAccount, UpdateEstateItem, UpdatePlotReceipt, UpdatePlotSale.

## R7

- **Titles**: 57.
- **Existing applications**: MemberManagementSystem.
- **Candidate workflows**: Members, DatabaseSetup.
- **Evidence**: Ownership inventory records member CRUD and database initialization.
- **Gaps / verification required**: Add or demonstrate plans, expiry, renewal and check-in; member CRUD alone is not gym membership delivery.
- **Delivery status**: Planned; no runtime acceptance asserted.

Ownership source: [MemberManagementSystem project](../../MemberManagementSystem/MemberManagementSystem/MemberManagementSystem.csproj); candidate action identifiers: CreateMember, DeleteMember, GetMembers, InitializeMemberDatabase, UpdateMember.

## R8

- **Titles**: 61.
- **Existing applications**: PayrollSystem.
- **Candidate workflows**: Employees, PayrollProcessing, PayrollReports.
- **Evidence**: PayrollProcessingSavePayrollService.cs was read: required-field validation, calculation delegation, and transaction setup exist. Inventory includes CalculatePayroll and GetPayslipReport.
- **Gaps / verification required**: Verify deterministic supplied-rate examples, gross/deduction/net consistency, saved payslip history, sample database, report prerequisites, and retry behavior. Existing local deduction policy is not a universal statutory calculation.
- **Delivery status**: Planned; no runtime acceptance asserted.

Ownership source: [PayrollSystem project](../../PayrollSystem/PayrollSystem/PayrollSystem.csproj); candidate action identifiers: CalculatePayroll, CreateEmployee, DeleteEmployee, GetEmployeeDetails, GetEmployees, GetNextPayrollNumber, GetPayrollEmployee, GetPayrollHistory, GetPayslipReport, GetWeeklyPayrollReport, SavePayroll, ShowPayrollReports, UpdateEmployee.

## R9

- **Titles**: 62.
- **Existing applications**: LeaveManagementSystem, HumanResourceManagementSystem.
- **Candidate workflows**: LeaveApplications, LeaveHistory, LeaveRecords, Attendance, Employees.
- **Evidence**: Ownership inventory records leave capture/history and employee attendance; it does not establish shift scheduling or approval transitions.
- **Gaps / verification required**: Keep LeaveManagementSystem primary for the leave/shift title; HumanResourceManagementSystem remains a supporting reference and independent application. Add or demonstrate decisions, shift conflict checks and schedule visibility without cross-application database coupling.
- **Delivery status**: Planned; no runtime acceptance asserted.

Ownership source: [LeaveManagementSystem project](../../LeaveManagementSystem/LeaveManagementSystem/LeaveManagementSystem.csproj); candidate action identifiers: ApplyLeave, CreateEmployee, DeleteEmployee, GetAllEmployeesReport, GetEmployeeDetails, GetEmployees, GetLeaveApplicants, GetLeaveEmployee, GetLeaveHistory, GetNextEmployeeNumber, GetNextLeaveNumber, GetSelectedEmployeeReport, UpdateEmployee.
Ownership source: [HumanResourceManagementSystem project](../../HumanResourceManagementSystem/HumanResourceManagementSystem/HumanResourceManagementSystem.csproj); candidate action identifiers: CreateAttendance, CreateEmployee, CreateLeave, DeleteAttendance, DeleteEmployee, DeleteLeave, FindEmployees, FindLeaves, GetAttendance, GetAttendanceDetails, GetEmployeeDetails, GetEmployees, GetLeaveDetails, GetLeaves, GetNextAttendanceNumber, GetNextLeaveNumber, UpdateAttendance, UpdateEmployee, UpdateLeave.

## R10

- **Titles**: 90.
- **Existing applications**: HumanResourceManagementSystem.
- **Candidate workflows**: DatabaseBackup.
- **Evidence**: Ownership inventory records BackupDatabase only. RealEstateManagementSystem also has BackupCompanyDatabase, but its provider differs and is not proof of SQL backup/restore.
- **Gaps / verification required**: Verify actual database backup and add or demonstrate restore into an explicitly confirmed disposable target, content verification, failure recovery and provider prerequisites. Support at least one documented SQL database provider; do not imply support for every provider.
- **Delivery status**: Planned; no runtime acceptance asserted.

Ownership source: [HumanResourceManagementSystem project](../../HumanResourceManagementSystem/HumanResourceManagementSystem/HumanResourceManagementSystem.csproj); candidate action identifiers: BackupDatabase.

## Acceptance and mapping policy

- A mapping is a starting point for implementation planning. Inspect the corresponding contracts, handlers, storage, and screens before extending it.
- For a new title, choose a System-suffixed application name during technical planning. For a mapped title, retain its existing name; no new name is invented by this specification.
- Prefer extending an existing host only where its boundaries and existing schema permit it. If a new workflow needs data that cannot be represented under preserved schemas, plan a separate application/store unless a later explicit request authorizes schema additions.
- Do not inject action services into each other or copy unrelated workflow contracts to facilitate reuse. Shared capabilities retain one explicit owner.
- A title moves to Accepted only after its own core capabilities, sample setup, validation/failure scenarios, restart checks and governing repository checks pass. Architectural migration status does not substitute for this evidence.
- Store implementation acceptance evidence alongside the delivered title instructions, with date, environment, steps, expected/observed results and limitations. This register currently records discovery only.


## Planning refinement — 2026-11-23

The original R1–R10 entries are discovery candidates, not mandatory host assignments. Phase 0 source/schema inspection refined M1: title 4 lacks durable historical price/quantity/tender; titles 6/7/14 lack serial/bin/threshold state; title 5 lacks client operation identity needed for reliable replay. BusinessPracticeSystem is therefore the primary independent practice host for all M1 titles, with a new SQLite schema. Original CafePointOfSaleSystem, BakeryInventorySystem and InventorySystem remain unchanged and available. No cross-app action calls, hidden metadata in descriptions, or dual-database writes are planned to preserve a nominal reuse mapping.

Bakery historical OUTTOTPRICE can safely support a separately owned read-only daily summary without changing its legacy report calculation; that optional extension is not part of M1 acceptance or a substitute for its retry-safe sale ledger. Later reuse candidates (Enrollment, SchoolLibrary, Payroll) have an explicit capability/schema gate and independent category-store fallback in [collection-roadmap.md](collection-roadmap.md). See [research.md](research.md) for evidence and alternatives.
