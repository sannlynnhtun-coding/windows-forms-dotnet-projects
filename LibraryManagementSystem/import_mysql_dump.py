"""Import a Library Management phpMyAdmin dump into a new SQLite database."""

import argparse
from contextlib import closing
from pathlib import Path
import re
import sqlite3


STRING = re.compile(r"'(?:[^'\\]|\\.|'')*'", re.DOTALL)
TOKEN = re.compile(STRING.pattern + r"|\b0x([0-9a-fA-F]+)\b", re.DOTALL)
INSERT = re.compile(r"^INSERT INTO `(\w+)`", re.MULTILINE)
TABLES = {
    "tblbooknumber",
    "tblbooks",
    "tblborrow",
    "tblborrower",
    "tblcategory",
    "tbllogs",
    "tblpayment",
    "tblreturn",
    "tbluser",
}
ESCAPES = {"0": "\0", "b": "\b", "n": "\n", "r": "\r", "t": "\t", "Z": "\x1a"}


def convert_string(match):
    value = match.group()[1:-1]
    value = re.sub(r"\\(.)|''", lambda escape: (
        "'" if escape.group(1) is None else ESCAPES.get(escape.group(1), escape.group(1))
    ), value, flags=re.DOTALL)

    if "\0" in value:
        return "CAST(X'" + value.encode("utf-8").hex() + "' AS TEXT)"

    return "'" + value.replace("'", "''") + "'"


def insert_statements(dump):
    for match in INSERT.finditer(dump):
        if match.group(1) not in TABLES:
            raise ValueError(f"Unexpected table in dump: {match.group(1)}")

        cursor = match.end()
        while cursor < len(dump):
            if dump[cursor] == ";":
                yield TOKEN.sub(
                    lambda token: "X'" + token.group(1) + "'" if token.group(1) else convert_string(token),
                    dump[match.start():cursor + 1],
                )
                break

            if dump[cursor] == "'":
                literal = STRING.match(dump, cursor)
                if literal is None:
                    raise ValueError("Unterminated MySQL string")
                cursor = literal.end()
            else:
                cursor += 1
        else:
            raise ValueError("Unterminated INSERT statement")


def convert(dump_path, output):
    dump = dump_path.read_text(encoding="utf-8-sig")
    schema = Path(__file__).with_name("schema.sql").read_text(encoding="utf-8")
    statements = list(insert_statements(dump))
    if not statements:
        raise ValueError("No supported INSERT statements found")

    output.parent.mkdir(parents=True, exist_ok=True)
    output.touch(exist_ok=False)

    try:
        with closing(sqlite3.connect(output)) as database, database:
            database.executescript(schema)
            for statement in statements:
                database.execute(statement)

            for table, next_id in re.findall(
                r"ALTER TABLE `(\w+)`\s+MODIFY `\w+` [^;]+?AUTO_INCREMENT=(\d+);", dump
            ):
                if table not in TABLES:
                    raise ValueError(f"Unexpected sequence table: {table}")

                last_id = int(next_id) - 1
                changed = database.execute(
                    "UPDATE sqlite_sequence SET seq=max(seq, ?) WHERE name=?", (last_id, table)
                ).rowcount
                if not changed:
                    database.execute(
                        "INSERT INTO sqlite_sequence(name, seq) VALUES (?, ?)", (table, last_id)
                    )

            if database.execute("PRAGMA integrity_check").fetchone() != ("ok",):
                raise ValueError("The converted database failed its integrity check")
    except Exception:
        output.unlink(missing_ok=True)
        raise


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("dump", type=Path, help="UTF-8 phpMyAdmin dump of the Library Management database")
    parser.add_argument("output", type=Path, help="Path for a new SQLite database")
    options = parser.parse_args()
    convert(options.dump, options.output)
    print(f"Converted database: {options.output}")
