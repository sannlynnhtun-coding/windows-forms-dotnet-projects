CREATE TABLE tblCategory (
    categoryId INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoryName TEXT,
    categoryImage BLOB
);

CREATE TABLE tblProduct (
    productId INTEGER PRIMARY KEY AUTOINCREMENT,
    productName TEXT,
    productPriceCents INTEGER,
    productImage BLOB,
    categoryId INTEGER REFERENCES tblCategory(categoryId)
);

CREATE TABLE tblTransaction (
    transactionId INTEGER PRIMARY KEY AUTOINCREMENT,
    transactionDate TEXT
);

CREATE TABLE tblUsers (
    userId INTEGER PRIMARY KEY AUTOINCREMENT,
    userName TEXT NOT NULL,
    password TEXT NOT NULL,
    name TEXT,
    surname TEXT,
    email TEXT
);

CREATE TABLE tblTransactionItem (
    transactionItemId INTEGER PRIMARY KEY AUTOINCREMENT,
    transactionId INTEGER REFERENCES tblTransaction(transactionId),
    productId INTEGER REFERENCES tblProduct(productId),
    userId INTEGER REFERENCES tblUsers(userId)
);
