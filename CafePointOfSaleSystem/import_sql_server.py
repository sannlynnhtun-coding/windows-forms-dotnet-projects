"""Copy a SQL Server Cafe Point of Sale database to a new SQLite database."""
import argparse
from base64 import b64decode
from decimal import Decimal
from contextlib import closing
import json
from pathlib import Path
import sqlite3
import subprocess


def sql_json(server, database, query):
    result = subprocess.run(
        ["sqlcmd", "-S", server, "-E", "-C", "-d", database, "-b", "-y", "0",
         "-f", "65001", "-Q", "SET NOCOUNT ON; " + query + " FOR JSON PATH, INCLUDE_NULL_VALUES;"],
        check=True, stdout=subprocess.PIPE, encoding="utf-8-sig",
    )
    return json.loads("".join(result.stdout.splitlines()).strip() or "[]", parse_float=Decimal)


def convert(server, source, output):
    schema = Path(__file__).with_name("schema.sql").read_text(encoding="utf-8-sig")
    meta = sql_json(
        server, source,
        "SELECT TABLE_NAME AS table_name, COLUMN_NAME AS column_name, DATA_TYPE AS data_type "
        "FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA='dbo'",
    )
    types = {(entry["table_name"], entry["column_name"]): entry["data_type"] for entry in meta}

    sequences = sql_json(
        server, source,
        "SELECT OBJECT_NAME(object_id) AS table_name, CONVERT(bigint, last_value) AS last_value "
        "FROM sys.identity_columns WHERE OBJECTPROPERTY(object_id, 'IsUserTable') = 1",
    )

    output.parent.mkdir(parents=True, exist_ok=True)
    output.touch(exist_ok=False)

    try:
        with closing(sqlite3.connect(output)) as database, database:
            database.executescript(schema)
            tables = database.execute("SELECT name FROM sqlite_schema WHERE type='table' AND name NOT LIKE 'sqlite_%'").fetchall()
            for (table,) in tables:
                columns = [column[1] for column in database.execute(f'PRAGMA table_info("{table}")')]
                source_columns = ["productPrice" if column == "productPriceCents" else column for column in columns]
                names = ", ".join(
                    f"CAST([{column}] AS varbinary(max)) AS [{column}]"
                    if types[(table, column)] == "image" else f"[{column}]"
                    for column in source_columns
                )
                values = sql_json(server, source, f"SELECT {names} FROM [dbo].[{table}]")
                parameters = ", ".join("?" for _ in columns)

                def value(row, column):
                    item = row[column]
                    kind = types[(table, column)]
                    if item is None:
                        return None
                    if kind == "image":
                        return b64decode(item, validate=True)
                    if table == "tblProduct" and column == "productPrice":
                        return int(Decimal(item) * 100)
                    if item is not None and kind == "datetime":
                        return item.replace("T", " ", 1)
                    return item

                database.executemany(
                    f'INSERT INTO "{table}" VALUES ({parameters})',
                    (tuple(value(row, column) for column in source_columns) for row in values),
                )

            table_names = {table for (table,) in tables}
            for sequence in sequences:
                table = sequence["table_name"]
                last = sequence["last_value"]

                if table in table_names and last is not None:
                    changed = database.execute(
                        "UPDATE sqlite_sequence SET seq=max(seq, ?) WHERE name=?", (last, table)
                    ).rowcount
                    if not changed:
                        database.execute(
                            "INSERT INTO sqlite_sequence(name, seq) VALUES (?, ?)", (table, last)
                        )

            if database.execute("PRAGMA foreign_key_check").fetchone() is not None:
                raise ValueError("The converted database contains invalid relationships")

            if database.execute("PRAGMA integrity_check").fetchone() != ("ok",):
                raise ValueError("The converted database failed its integrity check")
    except Exception:
        output.unlink(missing_ok=True)
        raise


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("server", help="SQL Server name or LocalDB instance pipe")
    parser.add_argument("database", help="Name of the attached Cafe database")
    parser.add_argument("output", type=Path)
    options = parser.parse_args()
    convert(options.server, options.database, options.output)
    print(f"Converted database: {options.output}")
