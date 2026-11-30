CREATE TABLE "autonumber" (
    "id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    "autoname" TEXT COLLATE NOCASE NOT NULL,
    "strnum" INTEGER NOT NULL,
    "increment" INTEGER NOT NULL
);

CREATE TABLE "employee" (
    "emp_code" TEXT COLLATE NOCASE NOT NULL PRIMARY KEY,
    "emp_fname" TEXT COLLATE NOCASE DEFAULT NULL,
    "emp_lname" TEXT COLLATE NOCASE DEFAULT NULL,
    "emp_mname" TEXT COLLATE NOCASE DEFAULT NULL,
    "address" TEXT COLLATE NOCASE DEFAULT NULL,
    "contact" INTEGER DEFAULT NULL,
    "status" TEXT COLLATE NOCASE DEFAULT NULL,
    "birth_date" TEXT DEFAULT NULL,
    "birth_place" TEXT COLLATE NOCASE DEFAULT NULL,
    "emp_sex" TEXT COLLATE NOCASE DEFAULT NULL,
    "emp_age" INTEGER DEFAULT NULL,
    "emerg_contct" INTEGER DEFAULT NULL
);

CREATE UNIQUE INDEX "employee_emp_code" ON "employee" ("emp_code");

CREATE TABLE "employee_workinfo" (
    "id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    "emp_code" TEXT COLLATE NOCASE NOT NULL,
    "d_rate" INTEGER DEFAULT NULL,
    "p_method" TEXT COLLATE NOCASE DEFAULT NULL,
    "position" TEXT COLLATE NOCASE DEFAULT NULL,
    "w_status" TEXT COLLATE NOCASE DEFAULT NULL,
    "d_hired" TEXT DEFAULT NULL
);

CREATE UNIQUE INDEX "employee_workinfo_emp_code_2" ON "employee_workinfo" ("emp_code");

CREATE INDEX "employee_workinfo_emp_code" ON "employee_workinfo" ("emp_code");

CREATE TABLE "other_deduction" (
    "KEY" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    "trans_id" TEXT COLLATE NOCASE NOT NULL,
    "emp_code" TEXT COLLATE NOCASE DEFAULT NULL,
    "deduct1" TEXT COLLATE NOCASE DEFAULT NULL,
    "ded_amount1" INTEGER DEFAULT NULL,
    "deduct2" TEXT COLLATE NOCASE DEFAULT NULL,
    "ded_amount2" INTEGER DEFAULT NULL,
    "deduct3" TEXT COLLATE NOCASE DEFAULT NULL,
    "ded_amount3" INTEGER DEFAULT NULL,
    "deduct4" TEXT COLLATE NOCASE DEFAULT NULL,
    "ded_amount4" INTEGER DEFAULT NULL,
    "total_ded" INTEGER DEFAULT NULL
);

CREATE TABLE "payroll" (
    "KEY" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    "emp_code" TEXT COLLATE NOCASE NOT NULL,
    "num_days" INTEGER DEFAULT NULL,
    "r_wage" INTEGER DEFAULT NULL,
    "overtime" INTEGER DEFAULT NULL,
    "hol_pay" INTEGER DEFAULT NULL,
    "gross_sal" INTEGER DEFAULT NULL,
    "cash_ad" INTEGER DEFAULT NULL,
    "bread_vale" INTEGER DEFAULT NULL,
    "philhealth" INTEGER DEFAULT NULL,
    "pag-ibig" INTEGER DEFAULT NULL,
    "net_income" INTEGER DEFAULT NULL,
    "remarks" TEXT COLLATE NOCASE DEFAULT NULL,
    "dateissued" TEXT NOT NULL,
    "trans_id" TEXT COLLATE NOCASE NOT NULL DEFAULT '0',
    "user_id" INTEGER DEFAULT NULL
);

CREATE INDEX "payroll_user_id" ON "payroll" ("user_id");

CREATE INDEX "payroll_trans_id" ON "payroll" ("trans_id");

CREATE INDEX "payroll_emp_code" ON "payroll" ("emp_code");

CREATE TABLE "user" (
    "user_id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    "name" TEXT COLLATE NOCASE,
    "username" TEXT COLLATE NOCASE DEFAULT NULL,
    "pass" TEXT COLLATE NOCASE DEFAULT NULL,
    "type" TEXT COLLATE NOCASE DEFAULT NULL
);
