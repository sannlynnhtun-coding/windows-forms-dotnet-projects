"""Report migrated slices and remaining legacy business code without claiming compliance."""
from pathlib import Path
import json
import re
import sys
import xml.etree.ElementTree as ET

root = Path(__file__).resolve().parents[1]
entries = json.loads((root / "migration-projects.json").read_text())
projects = []
sql = re.compile(r"\b(?:SELECT\s+.+?\s+FROM|INSERT\s+INTO|DELETE\s+FROM|UPDATE\s+\w+\s+SET)\b", re.I | re.S)
for entry in entries:
    project = root / entry["project"]
    parent = project.parent
    files = set()
    for node in ET.parse(project).iter("Compile"):
        include = node.get("Include")
        if not include or include.startswith(".."):
            continue
        if "*" in include:
            files.update(parent.glob(include.replace("\\", "/")))
        else:
            files.add(parent / include)
    legacy = []
    legacy_ef = []
    violations = []
    for path in sorted(files):
        if not path.is_file() or path.name.endswith(".Designer.cs") or path.name.endswith(".designer.cs"):
            continue
        text = path.read_text(encoding="utf-8-sig")
        # Ignore line comments but retain SQL in string literals.
        text = re.sub(r"(?m)^\s*//.*$", "", text)
        if "using System.Windows.Forms;" in text and re.search(r"partial\s+class\s+\w+(?:\s*:\s*Form)?", text) and re.search(r"\bDatabase1Entities\b|\.SaveChanges\s*\(|\.tbl[A-Z]\w*\b", text):
            legacy_ef.append(str(path.relative_to(root)).replace("\\", "/"))
        if sql.search(text) and not path.is_relative_to(parent / "Features") and not path.is_relative_to(parent / "Shared"):
            legacy.append(str(path.relative_to(root)).replace("\\", "/"))
        elif sql.search(text) and re.search(r"partial\s+class\s+\w+(?:\s*:\s*Form)?", text):
            legacy.append(str(path.relative_to(root)).replace("\\", "/"))
    slices = sorted(path.name for path in (parent / "Features").iterdir() if path.is_dir())
    composition=(parent/"Shared/AppServices.cs").read_text()
    for name in slices:
        folder=parent/"Features"/name
        registration=folder/(name+"Registration.cs")
        if not registration.exists() or "Add"+name+"Feature" not in registration.read_text():
            violations.append(name+": missing explicit registration")
        if "Add"+name+"Feature()" not in composition:
            violations.append(name+": not registered in the composition root")
        service=folder/(name+"Service.cs")
        if not service.exists():
            continue  # A screen with no business action needs only its view and registration.
        source=service.read_text()
        models=folder/(name+"Models.cs")
        if not models.exists():
            violations.append(name+": missing models")
        else:
            model_source=models.read_text()
            for suffix in ["Request","Response"]:
                if not re.search(r"sealed\s+record\s+"+re.escape(name+suffix)+r"\b",model_source):
                    violations.append(name+": missing immutable "+suffix)
        if re.search(r"\bMessageBox\b|using System.Windows.Forms",source):
            violations.append(name+": service depends on presentation")
        for other in re.findall(r"using "+re.escape(entry["name"])+r"\.Features\.(\w+)",source):
            if other!=name:
                violations.append(name+": service references another feature: "+other)
        if re.search(r"\b(?:MediatR|Scrutor|AddMediatR|AddMediatr)\b",source+composition):
            violations.append(name+": reflection-based feature dispatch")
    projects.append({
        "application": entry["name"],
        "resultContract": str((parent / "Shared/Result.cs").relative_to(root)).replace("\\", "/"),
        "explicitCompositionRoot": str((parent / "Shared/AppServices.cs").relative_to(root)).replace("\\", "/"),
        "features": slices,
        "remainingLegacySqlFiles": sorted(set(legacy)),
        "remainingLegacyEntityFrameworkForms": sorted(set(legacy_ef)),
        "architectureViolations": violations,
        "fullyMigrated": entry["name"] in {"MemberManagementSystem", "BillingSystem", "PizzaOrderingSystem", "CafePointOfSaleSystem", "PayrollSystem", "SchoolLibrarySystem", "LibraryManagementSystem", "LeaveManagementSystem", "InventorySystem", "HumanResourceManagementSystem", "BakeryInventorySystem", "EnrollmentSystem", "RealEstateManagementSystem"} and not legacy and not legacy_ef and not violations,
    })
report = {"fullyMigrated": all(p["fullyMigrated"] for p in projects), "projects": projects}
output = root / "architecture/migration-status.json"
output.write_text(json.dumps(report, indent=2), encoding="utf-8")
for project in projects:
    print(f"{project['application']}: {len(project['features'])} feature folders; "
          f"{len(project['remainingLegacySqlFiles'])} legacy SQL files and "
          f"{len(project['remainingLegacyEntityFrameworkForms'])} legacy EF forms; "
          f"{len(project['architectureViolations'])} boundary violations")
    for violation in project["architectureViolations"]: print("  "+violation)
print("All existing business code migrated:", report["fullyMigrated"])

if not report["fullyMigrated"]: sys.exit(1)
