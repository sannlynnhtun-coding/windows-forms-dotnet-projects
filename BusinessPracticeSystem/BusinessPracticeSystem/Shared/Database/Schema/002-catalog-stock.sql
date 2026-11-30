CREATE TABLE Product (
 ScopeId TEXT NOT NULL, ProductId TEXT NOT NULL, Sku TEXT NOT NULL CHECK(length(trim(Sku))>0),
 Name TEXT NOT NULL CHECK(length(trim(Name))>0), Unit TEXT NOT NULL CHECK(length(trim(Unit))>0),
 UnitPriceScaled INTEGER NOT NULL CHECK(UnitPriceScaled>=0), Category TEXT NOT NULL DEFAULT '',
 Active INTEGER NOT NULL DEFAULT 1 CHECK(Active IN(0,1)), Revision INTEGER NOT NULL DEFAULT 1 CHECK(Revision>0),
 ReorderQuantityScaled INTEGER CHECK(ReorderQuantityScaled>=0), PRIMARY KEY(ScopeId,ProductId),
 UNIQUE(ScopeId,Sku), FOREIGN KEY(ScopeId) REFERENCES Scope(ScopeId)
);
-- statement
CREATE TABLE ProductIdentifier (
 ScopeId TEXT NOT NULL, IdentifierType TEXT NOT NULL CHECK(IdentifierType IN('Barcode','Serial','IMEI')),
 Value TEXT NOT NULL CHECK(length(trim(Value))>0), ProductId TEXT NOT NULL,
 PRIMARY KEY(ScopeId,IdentifierType,Value), FOREIGN KEY(ScopeId,ProductId) REFERENCES Product(ScopeId,ProductId)
);
-- statement
CREATE TABLE BookMetadata (
 ScopeId TEXT NOT NULL, ProductId TEXT NOT NULL, Isbn TEXT, Title TEXT NOT NULL CHECK(length(trim(Title))>0),
 Author TEXT NOT NULL CHECK(length(trim(Author))>0), Publisher TEXT, PRIMARY KEY(ScopeId,ProductId),
 FOREIGN KEY(ScopeId,ProductId) REFERENCES Product(ScopeId,ProductId)
);
-- statement
CREATE TABLE Variant (
 ScopeId TEXT NOT NULL, VariantId TEXT NOT NULL, ProductId TEXT NOT NULL,
 Size TEXT NOT NULL CHECK(length(trim(Size))>0), Color TEXT NOT NULL CHECK(length(trim(Color))>0),
 PRIMARY KEY(ScopeId,VariantId), UNIQUE(ScopeId,ProductId,Size,Color),
 FOREIGN KEY(ScopeId,ProductId) REFERENCES Product(ScopeId,ProductId)
);
-- statement
CREATE TABLE Batch (
 ScopeId TEXT NOT NULL, BatchId TEXT NOT NULL, ProductId TEXT NOT NULL, BatchNumber TEXT NOT NULL,
 ExpiryDate TEXT NOT NULL CHECK(length(ExpiryDate)=10), PRIMARY KEY(ScopeId,BatchId),
 UNIQUE(ScopeId,ProductId,BatchNumber), FOREIGN KEY(ScopeId,ProductId) REFERENCES Product(ScopeId,ProductId)
);
-- statement
CREATE TABLE SerializedUnit (
 ScopeId TEXT NOT NULL, SerialKind TEXT NOT NULL CHECK(SerialKind IN('Serial','IMEI')), SerialValue TEXT NOT NULL,
 ProductId TEXT NOT NULL, State TEXT NOT NULL CHECK(State IN('Available','Sold')), SaleId TEXT,
 CHECK(length(trim(SerialValue))>0),
 CHECK(SerialKind<>'IMEI' OR (length(SerialValue)=15 AND SerialValue NOT GLOB '*[^0-9]*')),
 CHECK((State='Available' AND SaleId IS NULL) OR (State='Sold' AND SaleId IS NOT NULL)),
 PRIMARY KEY(ScopeId,SerialKind,SerialValue), FOREIGN KEY(ScopeId,ProductId) REFERENCES Product(ScopeId,ProductId),
 FOREIGN KEY(ScopeId,SaleId) REFERENCES Sale(ScopeId,SaleId) DEFERRABLE INITIALLY DEFERRED
);
-- statement
CREATE TABLE Bin (ScopeId TEXT NOT NULL, BinId TEXT NOT NULL, Code TEXT NOT NULL, Label TEXT NOT NULL,
 PRIMARY KEY(ScopeId,BinId), UNIQUE(ScopeId,Code), FOREIGN KEY(ScopeId) REFERENCES Scope(ScopeId));
-- statement
CREATE TABLE StockBalance (
 ScopeId TEXT NOT NULL, ProductId TEXT NOT NULL, VariantKey TEXT NOT NULL DEFAULT '', BatchKey TEXT NOT NULL DEFAULT '',
 BinKey TEXT NOT NULL DEFAULT '', BranchId TEXT NOT NULL DEFAULT '', QuantityScaled INTEGER NOT NULL CHECK(QuantityScaled>=0),
 PRIMARY KEY(ScopeId,ProductId,VariantKey,BatchKey,BinKey,BranchId), FOREIGN KEY(ScopeId,ProductId) REFERENCES Product(ScopeId,ProductId)
);
-- statement
CREATE TABLE StockMovement (
 ScopeId TEXT NOT NULL, MovementId TEXT NOT NULL, OperationId TEXT NOT NULL, ProductId TEXT NOT NULL,
 VariantKey TEXT NOT NULL DEFAULT '', BatchKey TEXT NOT NULL DEFAULT '', BinKey TEXT NOT NULL DEFAULT '', BranchId TEXT NOT NULL DEFAULT '',
 QuantityScaled INTEGER NOT NULL CHECK(QuantityScaled<>0), MovementKind TEXT NOT NULL CHECK(MovementKind IN('Receive','Produce','Sell','Return','Transfer','Dispatch')),
 RecordedAt TEXT NOT NULL, PRIMARY KEY(ScopeId,MovementId), FOREIGN KEY(ScopeId,ProductId) REFERENCES Product(ScopeId,ProductId),
 FOREIGN KEY(ScopeId,OperationId) REFERENCES Operation(ScopeId,OperationId) DEFERRABLE INITIALLY DEFERRED
);
-- statement
CREATE TABLE Party (
 ScopeId TEXT NOT NULL, PartyId TEXT NOT NULL, Type TEXT NOT NULL CHECK(Type IN('Customer','Supplier','Vendor')),
 Reference TEXT NOT NULL CHECK(length(trim(Reference))>0), Name TEXT NOT NULL CHECK(length(trim(Name))>0), Revision INTEGER NOT NULL DEFAULT 1 CHECK(Revision>0),
 PRIMARY KEY(ScopeId,PartyId), UNIQUE(ScopeId,Type,Reference), FOREIGN KEY(ScopeId) REFERENCES Scope(ScopeId)
);
-- statement
CREATE INDEX IX_ProductSearch ON Product(ScopeId,Name);
