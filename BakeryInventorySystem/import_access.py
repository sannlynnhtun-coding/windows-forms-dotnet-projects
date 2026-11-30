"""Copy the Bakery Inventory Access file to a new SQLite database."""
import argparse
from contextlib import closing
from pathlib import Path
import sqlite3
import subprocess


def convert(source, output, jars):
    project = Path(__file__).resolve().parent
    with output.open("xb"):
        pass

    try:
        data = subprocess.run(
            ["java", "-cp", str(jars / "*"), str(project / "ExportBakeryAccess.java"), str(source)],
            check=True, stdout=subprocess.PIPE, encoding="utf-8",
        ).stdout
        schema = (project / "schema.sql").read_text(encoding="utf-8-sig")
        with closing(sqlite3.connect(output)) as database:
            database.executescript("BEGIN;\n" + schema + "\n" + data + "\nCOMMIT;")
            if database.execute("PRAGMA integrity_check").fetchone() != ("ok",):
                raise ValueError("The converted database failed its integrity check")
    except Exception:
        output.unlink(missing_ok=True)
        raise


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", type=Path)
    parser.add_argument("output", type=Path)
    parser.add_argument("jars", type=Path, help="Directory containing Jackcess and its dependencies")
    options = parser.parse_args()
    options.output.parent.mkdir(parents=True, exist_ok=True)
    convert(options.source, options.output, options.jars)
    print(f"Converted database: {options.output}")
