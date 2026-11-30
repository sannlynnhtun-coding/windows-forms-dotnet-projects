CREATE TABLE Sale (
 ScopeId TEXT NOT NULL, SaleId TEXT NOT NULL, OperationId TEXT NOT NULL, BusinessDate TEXT NOT NULL, BranchId TEXT NOT NULL DEFAULT '',
 Currency TEXT NOT NULL, GrossMinor INTEGER NOT NULL CHECK(GrossMinor>=0), TaxMinor INTEGER NOT NULL CHECK(TaxMinor>=0),
 TotalMinor INTEGER NOT NULL CHECK(TotalMinor=GrossMinor+TaxMinor), TenderMinor INTEGER NOT NULL CHECK(TenderMinor>=TotalMinor),
 ChangeMinor INTEGER NOT NULL CHECK(ChangeMinor=TenderMinor-TotalMinor), SourceOrderId TEXT, PRIMARY KEY(ScopeId,SaleId),
 UNIQUE(ScopeId,OperationId), FOREIGN KEY(ScopeId) REFERENCES Scope(ScopeId),
 FOREIGN KEY(ScopeId,OperationId) REFERENCES Operation(ScopeId,OperationId) DEFERRABLE INITIALLY DEFERRED
);
-- statement
CREATE TABLE SaleLine (
 ScopeId TEXT NOT NULL, SaleId TEXT NOT NULL, LineNumber INTEGER NOT NULL CHECK(LineNumber>0), ProductId TEXT NOT NULL,
 Name TEXT NOT NULL, Unit TEXT NOT NULL, QuantityScaled INTEGER NOT NULL CHECK(QuantityScaled>0), UnitPriceScaled INTEGER NOT NULL CHECK(UnitPriceScaled>=0),
 VariantKey TEXT NOT NULL DEFAULT '', BatchKey TEXT NOT NULL DEFAULT '', SerialValue TEXT NOT NULL DEFAULT '', BinKey TEXT NOT NULL DEFAULT '',
 ChargesMinor INTEGER NOT NULL DEFAULT 0 CHECK(ChargesMinor>=0), LineTotalMinor INTEGER NOT NULL CHECK(LineTotalMinor>=0),
 PRIMARY KEY(ScopeId,SaleId,LineNumber), FOREIGN KEY(ScopeId,SaleId) REFERENCES Sale(ScopeId,SaleId), FOREIGN KEY(ScopeId,ProductId) REFERENCES Product(ScopeId,ProductId)
);
-- statement
CREATE TRIGGER SaleImmutable BEFORE UPDATE ON Sale BEGIN SELECT RAISE(ABORT,'Completed receipts are immutable'); END;
-- statement
CREATE TRIGGER SaleLineImmutable BEFORE UPDATE ON SaleLine BEGIN SELECT RAISE(ABORT,'Completed receipt lines are immutable'); END;
-- statement
CREATE INDEX IX_SaleDate ON Sale(ScopeId,BusinessDate);
-- statement
CREATE TABLE GarmentReturn (
 ScopeId TEXT NOT NULL, ReturnId TEXT NOT NULL, OperationId TEXT NOT NULL, SaleId TEXT NOT NULL, LineNumber INTEGER NOT NULL,
 QuantityScaled INTEGER NOT NULL CHECK(QuantityScaled>0), RefundMinor INTEGER NOT NULL CHECK(RefundMinor>=0),
 PRIMARY KEY(ScopeId,ReturnId), FOREIGN KEY(ScopeId,SaleId,LineNumber) REFERENCES SaleLine(ScopeId,SaleId,LineNumber),
 FOREIGN KEY(ScopeId,OperationId) REFERENCES Operation(ScopeId,OperationId) DEFERRABLE INITIALLY DEFERRED
);
-- statement
CREATE TABLE TableOrder (
 ScopeId TEXT NOT NULL, OrderId TEXT NOT NULL, TableCode TEXT NOT NULL CHECK(length(trim(TableCode))>0),
 State TEXT NOT NULL CHECK(State IN('Open','Settled')), Revision INTEGER NOT NULL CHECK(Revision>0), LinesJson TEXT NOT NULL CHECK(json_valid(LinesJson)), SaleId TEXT,
 PRIMARY KEY(ScopeId,OrderId), FOREIGN KEY(ScopeId) REFERENCES Scope(ScopeId), FOREIGN KEY(ScopeId,SaleId) REFERENCES Sale(ScopeId,SaleId)
);
-- statement
CREATE UNIQUE INDEX IX_OpenTable ON TableOrder(ScopeId,TableCode) WHERE State='Open';
-- statement
CREATE TABLE WholesaleOrder (
 ScopeId TEXT NOT NULL, OrderId TEXT NOT NULL, CustomerId TEXT NOT NULL, ExternalRef TEXT NOT NULL,
 State TEXT NOT NULL CHECK(State IN('Draft','Ready','Dispatched')), Revision INTEGER NOT NULL CHECK(Revision>0),
 LinesJson TEXT NOT NULL CHECK(json_valid(LinesJson)), TotalMinor INTEGER NOT NULL CHECK(TotalMinor>=0),
 AmountPaidMinor INTEGER NOT NULL DEFAULT 0 CHECK(AmountPaidMinor>=0 AND AmountPaidMinor<=TotalMinor),
 PRIMARY KEY(ScopeId,OrderId), UNIQUE(ScopeId,ExternalRef), FOREIGN KEY(ScopeId,CustomerId) REFERENCES Party(ScopeId,PartyId)
);
-- statement
CREATE TABLE PurchaseOrder (
 ScopeId TEXT NOT NULL, PurchaseOrderId TEXT NOT NULL, SupplierId TEXT NOT NULL,
 State TEXT NOT NULL CHECK(State IN('Draft','Ordered','PartReceived','Received','Closed')), Revision INTEGER NOT NULL CHECK(Revision>0),
 PRIMARY KEY(ScopeId,PurchaseOrderId), FOREIGN KEY(ScopeId,SupplierId) REFERENCES Party(ScopeId,PartyId)
);
-- statement
CREATE TABLE PurchaseOrderLine (
 ScopeId TEXT NOT NULL, PurchaseOrderId TEXT NOT NULL, ProductId TEXT NOT NULL, OrderedScaled INTEGER NOT NULL CHECK(OrderedScaled>0),
 ReceivedScaled INTEGER NOT NULL DEFAULT 0 CHECK(ReceivedScaled>=0 AND ReceivedScaled<=OrderedScaled), UnitPriceScaled INTEGER NOT NULL CHECK(UnitPriceScaled>=0),
 PRIMARY KEY(ScopeId,PurchaseOrderId,ProductId), FOREIGN KEY(ScopeId,PurchaseOrderId) REFERENCES PurchaseOrder(ScopeId,PurchaseOrderId),
 FOREIGN KEY(ScopeId,ProductId) REFERENCES Product(ScopeId,ProductId)
);
-- statement
CREATE TABLE GoodsReceipt (
 ScopeId TEXT NOT NULL, GoodsReceiptId TEXT NOT NULL, OperationId TEXT NOT NULL, PurchaseOrderId TEXT NOT NULL, LinesJson TEXT NOT NULL CHECK(json_valid(LinesJson)),
 PRIMARY KEY(ScopeId,GoodsReceiptId), FOREIGN KEY(ScopeId,PurchaseOrderId) REFERENCES PurchaseOrder(ScopeId,PurchaseOrderId),
 FOREIGN KEY(ScopeId,OperationId) REFERENCES Operation(ScopeId,OperationId) DEFERRABLE INITIALLY DEFERRED
);
-- statement
CREATE TABLE JewelryRate (
 ScopeId TEXT NOT NULL, RateId TEXT NOT NULL, Date TEXT NOT NULL, PricePerGram TEXT NOT NULL,
 Purity TEXT NOT NULL CHECK(length(trim(Purity))>0), PRIMARY KEY(ScopeId,RateId), FOREIGN KEY(ScopeId) REFERENCES Scope(ScopeId)
);
-- statement
CREATE TABLE VehicleCompatibility (
 ScopeId TEXT NOT NULL, ProductId TEXT NOT NULL, Make TEXT NOT NULL, Model TEXT NOT NULL,
 YearFrom INTEGER NOT NULL, YearTo INTEGER NOT NULL CHECK(YearTo>=YearFrom),
 PRIMARY KEY(ScopeId,ProductId,Make,Model,YearFrom,YearTo), FOREIGN KEY(ScopeId,ProductId) REFERENCES Product(ScopeId,ProductId)
);
