"""Copy a SQL Server HRMS database to a new SQLite database."""
import argparse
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
    return json.loads("".join(result.stdout.splitlines()).strip() or "[]")


def convert(server, source, output):
    schema = Path(__file__).with_name("schema.sql").read_text(encoding="utf-8-sig")
    meta = sql_json(
        server, source,
        "SELECT TABLE_NAME AS table_name, COLUMN_NAME AS column_name, DATA_TYPE AS data_type "
        "FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA='dbo'",
    )
    types = {(entry["table_name"], entry["column_name"]): entry["data_type"] for entry in meta}

    output.parent.mkdir(parents=True, exist_ok=True)
    output.touch(exist_ok=False)

    try:
        with closing(sqlite3.connect(output)) as database, database:
            database.executescript(schema)
            tables = database.execute("SELECT name FROM sqlite_schema WHERE type='table'").fetchall()
            for (table,) in tables:
                columns = [column[1] for column in database.execute(f'PRAGMA table_info("{table}")')]
                names = ", ".join(f"[{column}]" for column in columns)
                values = sql_json(server, source, f"SELECT {names} FROM [dbo].[{table}]")
                parameters = ", ".join("?" for _ in columns)

                def value(row, column):
                    item = row[column]
                    kind = types[(table, column)]
                    if item is not None and kind in ("nchar", "char"):
                        return item.rstrip(" ")
                    if item is not None and kind == "datetime":
                        return item.replace("T", " ", 1)
                    return item

                database.executemany(
                    f'INSERT INTO "{table}" VALUES ({parameters})',
                    (tuple(value(row, column) for column in columns) for row in values),
                )

            if database.execute("PRAGMA integrity_check").fetchone() != ("ok",):
                raise ValueError("The converted database failed its integrity check")
    except Exception:
        output.unlink(missing_ok=True)
        raise


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("server", help="SQL Server name or LocalDB instance pipe")
    parser.add_argument("database", help="Name of the attached HRMS database")
    parser.add_argument("output", type=Path)
    options = parser.parse_args()
    convert(options.server, options.database, options.output)
    print(f"Converted database: {options.output}")
