CREATE TABLE FulfillmentOrder (
 ScopeId TEXT NOT NULL, ExternalStore TEXT NOT NULL CHECK(length(ExternalStore) BETWEEN 1 AND 80), ExternalOrderId TEXT NOT NULL CHECK(length(ExternalOrderId) BETWEEN 1 AND 80),
 SourceHash TEXT NOT NULL, LinesJson TEXT NOT NULL CHECK(json_valid(LinesJson)),
 State TEXT NOT NULL CHECK(State IN('Imported','Picked','Packed','Dispatched')), Revision INTEGER NOT NULL CHECK(Revision>0), DispatchReference TEXT,
 PRIMARY KEY(ScopeId,ExternalStore,ExternalOrderId), FOREIGN KEY(ScopeId) REFERENCES Scope(ScopeId)
);
-- statement
CREATE TABLE Reservation (
 ScopeId TEXT NOT NULL, ReservationId TEXT NOT NULL, ExternalStore TEXT NOT NULL, ExternalOrderId TEXT NOT NULL,
 ProductId TEXT NOT NULL, VariantKey TEXT NOT NULL DEFAULT '', BatchKey TEXT NOT NULL DEFAULT '', BinKey TEXT NOT NULL DEFAULT '', BranchId TEXT NOT NULL DEFAULT '',
 QuantityScaled INTEGER NOT NULL CHECK(QuantityScaled>0), State TEXT NOT NULL CHECK(State IN('Active','Consumed','Released')),
 PRIMARY KEY(ScopeId,ReservationId), FOREIGN KEY(ScopeId,ProductId) REFERENCES Product(ScopeId,ProductId),
 FOREIGN KEY(ScopeId,ExternalStore,ExternalOrderId) REFERENCES FulfillmentOrder(ScopeId,ExternalStore,ExternalOrderId)
);
-- statement
CREATE TABLE Document (
 ScopeId TEXT NOT NULL, DocumentId TEXT NOT NULL, OperationId TEXT NOT NULL, Kind TEXT NOT NULL CHECK(Kind IN('Invoice','Receipt')),
 PartyJson TEXT NOT NULL CHECK(json_valid(PartyJson)), Currency TEXT NOT NULL, LinesJson TEXT NOT NULL CHECK(json_valid(LinesJson)),
 SubtotalMinor INTEGER NOT NULL CHECK(SubtotalMinor>=0), TaxMinor INTEGER NOT NULL CHECK(TaxMinor>=0),
 TotalMinor INTEGER NOT NULL CHECK(TotalMinor=SubtotalMinor+TaxMinor), PaymentId TEXT, InvoiceId TEXT,
 PRIMARY KEY(ScopeId,DocumentId), FOREIGN KEY(ScopeId) REFERENCES Scope(ScopeId),
 FOREIGN KEY(ScopeId,OperationId) REFERENCES Operation(ScopeId,OperationId) DEFERRABLE INITIALLY DEFERRED,
 FOREIGN KEY(ScopeId,InvoiceId) REFERENCES Document(ScopeId,DocumentId)
);
-- statement
CREATE TABLE DocumentPayment (
 ScopeId TEXT NOT NULL, PaymentId TEXT NOT NULL, OperationId TEXT NOT NULL, DocumentId TEXT NOT NULL,
 AmountMinor INTEGER NOT NULL CHECK(AmountMinor>0), PaidAt TEXT NOT NULL,
 PRIMARY KEY(ScopeId,PaymentId), FOREIGN KEY(ScopeId,DocumentId) REFERENCES Document(ScopeId,DocumentId),
 FOREIGN KEY(ScopeId,OperationId) REFERENCES Operation(ScopeId,OperationId) DEFERRABLE INITIALLY DEFERRED
);
-- statement
CREATE TRIGGER DocumentImmutable BEFORE UPDATE ON Document BEGIN SELECT RAISE(ABORT,'Document snapshots are immutable'); END;
