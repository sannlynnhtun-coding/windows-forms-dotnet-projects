CREATE TABLE Scope (
 ScopeId TEXT PRIMARY KEY, TitleId INTEGER NOT NULL CHECK(TitleId BETWEEN 1 AND 20),
 Dataset TEXT NOT NULL CHECK(length(trim(Dataset))>0), Currency TEXT NOT NULL CHECK(length(Currency)=3), TimeZoneId TEXT NOT NULL
);
-- statement
CREATE TABLE SchemaVersion (Version INTEGER PRIMARY KEY CHECK(Version>0), AppliedAt TEXT NOT NULL);
-- statement
CREATE TABLE PracticeMarker (Host TEXT PRIMARY KEY CHECK(Host='BusinessPracticeSystem'), Workspace TEXT NOT NULL, BranchId TEXT NOT NULL, FixtureVersion INTEGER NOT NULL CHECK(FixtureVersion=1));
-- statement
CREATE TABLE Operation (
 ScopeId TEXT NOT NULL, OperationId TEXT NOT NULL CHECK(length(OperationId)>0), Action TEXT NOT NULL,
 RequestHash TEXT NOT NULL, ResponseJson TEXT NOT NULL, Message TEXT NOT NULL, CommittedAt TEXT NOT NULL,
 PRIMARY KEY(ScopeId,OperationId), FOREIGN KEY(ScopeId) REFERENCES Scope(ScopeId)
);
