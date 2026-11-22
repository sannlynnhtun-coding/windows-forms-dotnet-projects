"""Check and render the exact-title practice collection index."""
import argparse
from collections import Counter
import json
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[1]


def expected(root=ROOT):
    entries = {}
    category = 0
    for line in (root / "specs/001-winforms-app-collection/capability-matrix.md").read_text(encoding="utf-8").splitlines():
        if line.startswith("## M"):
            category += 1
        if re.match(r"^\| \d+ \|", line):
            values = [x.strip() for x in line.split("|")[1:-1]]
            entries[int(values[0])] = (values[1], category)
    return entries


def validate(data, root=ROOT):
    errors = []
    if data.get("schemaVersion") != 1:
        errors.append("Unsupported collection schemaVersion")
    titles = data.get("titles", [])
    ids = [x.get("id") for x in titles]
    if ids != list(range(1, 101)):
        errors.append("Exactly 100 unique ordered IDs 1-100 are required")
    authority = expected(root)
    for entry in titles:
        identity = entry.get("id")
        known = authority.get(identity)
        if known != (entry.get("exactTitle"), entry.get("categoryId")):
            errors.append(f"Title {identity}: exact title/category drift")
        if entry.get("milestone") != "M" + str(entry.get("categoryId")):
            errors.append(f"Title {identity}: milestone/category mismatch")
        status = entry.get("status")
        if status not in ("Planned", "In progress", "Blocked", "Accepted"):
            errors.append(f"Title {identity}: invalid status")
        if status == "Blocked" and not entry.get("blockedReason"):
            errors.append(f"Title {identity}: blocked reason required")
        if status in ("In progress", "Accepted"):
            if not entry.get("implementedHost"):
                errors.append(f"Title {identity}: implemented host required")
            for key in ("projectPath",):
                path = entry.get(key)
                if not path or not (root / path).is_file():
                    errors.append(f"Title {identity}: missing {key}")
        if status == "Accepted":
            if not entry.get("entryAction"):
                errors.append(f"Title {identity}: missing entry action")
            doc = entry.get("instructionsPath")
            if not doc or not (root / doc).is_file():
                errors.append(f"Title {identity}: missing instructions")
            if not entry.get("evidencePaths"):
                errors.append(f"Title {identity}: missing acceptance evidence")
            for path in entry.get("evidencePaths", []):
                if not (root / path).is_file():
                    errors.append(f"Title {identity}: missing evidence {path}")
    return errors


def find(data, query):
    query = query.strip()
    if query.isdigit():
        return [x for x in data["titles"] if x["id"] == int(query)]
    return [x for x in data["titles"] if query.casefold() in x["exactTitle"].casefold()]


def render(data):
    lines = ["# Windows Forms Practice Collection", "", "Generated from applications.json. Planned titles are not launchable applications.", ""]
    for category in range(1, 8):
        entries = [x for x in data["titles"] if x["categoryId"] == category]
        counts = Counter(x["status"] for x in entries)
        lines += [f"## M{category}: {counts['Accepted']}/{len(entries)} accepted", "",
                  "| ID | Exact title | Status | Application / instructions |", "| --- | --- | --- | --- |"]
        for entry in entries:
            if entry["implementedHost"] and entry["instructionsPath"]:
                target = f"[{entry['implementedHost']}](../{entry['instructionsPath']})"
            else:
                target = f"Planned: {entry['plannedHost']}"
            reason = f" — {entry['blockedReason']}" if entry.get("blockedReason") else ""
            lines.append(f"| {entry['id']} | {entry['exactTitle']} | {entry['status']}{reason} | {target} |")
        lines.append("")
    return "\n".join(lines).rstrip() + "\n"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check", action="store_true")
    parser.add_argument("--write-index", action="store_true")
    parser.add_argument("--find")
    args = parser.parse_args()
    data = json.loads((ROOT / "collection/applications.json").read_text(encoding="utf-8"))
    errors = validate(data)
    if args.write_index and not errors:
        (ROOT / "collection/README.md").write_text(render(data), encoding="utf-8")
    if args.check:
        path = ROOT / "collection/README.md"
        if not path.exists() or path.read_text(encoding="utf-8") != render(data):
            errors.append("Readable index is missing or out of date; run --write-index")
    if args.find:
        print(json.dumps(find(data, args.find), indent=2, ensure_ascii=False))
    for error in errors:
        print("FAIL " + error)
    if not errors and not args.find:
        print("PASS collection: 100 exact title entries and valid metadata")
    return 1 if errors else 0


if __name__ == "__main__":
    raise SystemExit(main())
