"""Check common Turso infrastructure use in every declared Windows Forms application."""
import json
from pathlib import Path
import re
import sys
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
LIBRARY = (ROOT / "shared/TursoDatabase/TursoDatabase.csproj").resolve()
violations = []
entries = json.loads((ROOT / "migration-projects.json").read_text())

for entry in entries:
    project = ROOT / entry["project"]
    tree = ET.parse(project)
    references = {(project.parent / node.attrib["Include"].replace("\\", "/")).resolve()
                  for node in tree.iter("ProjectReference")}
    problems = []
    if LIBRARY not in references:
        problems.append("missing common Turso library reference")
    for node in tree.iter("PackageReference"):
        if node.get("Include") in {"Dapper", "Turso.Data.Sqlite.Provider"}:
            problems.append("database package version must be owned by the common library")
    uses_library = False
    for path in project.parent.rglob("*.cs"):
        if {"bin", "obj"}.intersection(path.relative_to(project.parent).parts):
            continue
        source = path.read_text(encoding="utf-8-sig")
        uses_library |= "TursoDatabase." in source
        if re.search(r"new\s+(?:(?:global::)?Turso(?:\.Data\.Sqlite)?\.)?(?:SqliteConnection|TursoConnection)\s*\(", source):
            problems.append(f"{path.relative_to(project.parent)}: construct connections in the common library")
        if re.search(r"new\s+(?:DynamicParameters|CommandDefinition)\s*\(|\.CreateParameter\s*\(|SqliteExtendedErrorCode", source):
            problems.append(f"{path.relative_to(project.parent)}: delegate parameter binding and error codes to the common library")
        if "VACUUM INTO" in source or '["Auth Token"]' in source:
            problems.append(f"{path.relative_to(project.parent)}: delegate backup SQL and token settings to the common library")
    if not uses_library:
        problems.append("application does not call common Turso methods")
    print(entry["name"] + ": " + ("PASS" if not problems else "FAIL"))
    violations.extend(entry["name"] + ": " + problem for problem in problems)

for violation in violations:
    print(violation)

print(f"{len(entries)} applications checked; {len(violations)} common Turso violations.")
sys.exit(bool(violations))
