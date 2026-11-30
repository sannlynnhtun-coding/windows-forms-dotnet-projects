CREATE TABLE BranchEvent (
 ScopeId TEXT NOT NULL, OriginBranchId TEXT NOT NULL, EventId TEXT NOT NULL, Sequence INTEGER NOT NULL CHECK(Sequence>0),
 Kind TEXT NOT NULL CHECK(Kind IN('SaleCommitted','StockReceived','CatalogRevised','CatalogConflictResolved')),
 BusinessId TEXT NOT NULL, PayloadHash TEXT NOT NULL, PayloadJson TEXT NOT NULL CHECK(json_valid(PayloadJson)), Timestamp TEXT NOT NULL,
 PRIMARY KEY(ScopeId,OriginBranchId,EventId), UNIQUE(ScopeId,OriginBranchId,Sequence), FOREIGN KEY(ScopeId) REFERENCES Scope(ScopeId)
);
-- statement
CREATE TABLE CatalogRevision (
 ScopeId TEXT NOT NULL, ProductId TEXT NOT NULL, RevisionId TEXT NOT NULL, ParentsJson TEXT NOT NULL CHECK(json_valid(ParentsJson)),
 SnapshotJson TEXT NOT NULL CHECK(json_valid(SnapshotJson)), OriginBranch TEXT NOT NULL,
 PRIMARY KEY(ScopeId,ProductId,RevisionId), FOREIGN KEY(ScopeId,ProductId) REFERENCES Product(ScopeId,ProductId)
);
-- statement
CREATE TABLE SyncConflict (
 ScopeId TEXT NOT NULL, ConflictId TEXT NOT NULL, ProductId TEXT NOT NULL, LeftRevisionId TEXT NOT NULL, RightRevisionId TEXT NOT NULL,
 State TEXT NOT NULL CHECK(State IN('Pending','Resolved')), ResolvedRevisionId TEXT,
 CHECK((State='Pending' AND ResolvedRevisionId IS NULL) OR (State='Resolved' AND ResolvedRevisionId IS NOT NULL)),
 PRIMARY KEY(ScopeId,ConflictId), FOREIGN KEY(ScopeId,ProductId,LeftRevisionId) REFERENCES CatalogRevision(ScopeId,ProductId,RevisionId),
 FOREIGN KEY(ScopeId,ProductId,RightRevisionId) REFERENCES CatalogRevision(ScopeId,ProductId,RevisionId)
);
