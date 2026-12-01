"""Check global workflow ownership, reusable helpers, and existing service boundaries."""
from collections import defaultdict
import json
from pathlib import Path
import re
import sys
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
MANIFEST = json.loads((ROOT / "architecture/workflow-ownership.json").read_text())
SQL = re.compile(r"\b(?:SELECT\s+.+?\s+FROM|INSERT\s+INTO|DELETE\s+FROM|UPDATE\s+\w+\s+SET)\b", re.I | re.S)
OLD_HELPERS = ("Sql", "FormUi", "FormPresentation", "RecordNumbers", "StudentRules", "EmployeeRules", "Sequences")
projects = []

for project in MANIFEST["projects"]:
    app = project["application"]
    project_file = ROOT / project["project"]
    parent = project_file.parent
    sources = {path: path.read_text(encoding="utf-8-sig") for path in parent.rglob("*.cs")
               if not {"bin", "obj"}.intersection(path.relative_to(parent).parts)}
    composition = (parent / "Shared/AppServices.cs").read_text()
    services = {a["serviceType"].split(".")[-1]: a for a in project["actions"] if a["serviceType"]}
    workflows = {a["directory"] for a in project["actions"] if a["kind"] == "workflow"}
    workflows.update(f["directory"] for f in project["forms"].values() if f["directory"].startswith("Features/"))
    violations, legacy_sql, legacy_ef = [], [], []
    declarations = defaultdict(list)
    action_folder_dirs = {a["directory"] + "/" + a["action"]
                          for a in project["actions"] if a.get("actionFolder", project.get("layout") == "action-folder")}
    expected_services = {
        (parent / a["directory"] / a["action"] if a.get("actionFolder", project.get("layout") == "action-folder") else parent / a["directory"])
        / (a["serviceType"].split(".")[-1] + ".cs")
        for a in project["actions"] if a["serviceType"]
    }

    for path, source in sources.items():
        local = path.relative_to(parent)
        if path.name.endswith("Service.cs") and path not in expected_services:
            violations.append(f"{local.as_posix()}: action service has no declared owner")
        if local.parts[0] == "Features":
            in_flat = len(local.parts) == 4 and "/".join(local.parts[:3]) in workflows
            in_action = len(local.parts) >= 5 and "/".join(local.parts[:4]) in action_folder_dirs
            if not (in_flat or in_action):
                violations.append(f"{local.as_posix()}: expected flat Features/<Group>/<Workflow>/ or action-folder ownership")
        if path.name.lower().endswith(".designer.cs"):
            continue  # Preserve framework-required generated members.
        text = re.sub(r"(?m)^\s*//.*$", "", source)
        form = bool(re.search(r"\bpartial\s+class\s+", text))
        if SQL.search(text) and (form or local.parts[0] not in {"Features", "Shared"}):
            legacy_sql.append(path.relative_to(ROOT).as_posix())
        if form and "using System.Windows.Forms;" in text and re.search(r"\bDatabase1Entities\b|\.SaveChanges\s*\(|\.tbl[A-Z]\w*\b", text):
            legacy_ef.append(path.relative_to(ROOT).as_posix())
        if path.name.endswith("Models.cs"):
            for name in re.findall(r"(?m)^\s*(?:public|internal)\s+(?:sealed\s+)?record\s+(\w+)", text):
                declarations[name].append(local.as_posix())
        for helper in OLD_HELPERS:
            if re.search(r"\b(?:static\s+class\s+" + helper + r"\b|" + helper + r"\s*\.)", text):
                violations.append(f"{local.as_posix()}: reusable {helper} must use Shared.DevCode extensions")
        if path.name != "DevCode.cs" and re.search(r"\bstring\.IsNullOr(?:Empty|WhiteSpace)\s*\(", text):
            violations.append(f"{local.as_posix()}: use receiver string validation")
        if re.search(r"\?\?\s*throw\b", text):
            violations.append(f"{local.as_posix()}: use a local and explicit null guard")
        if re.search(r"#pragma\s+warning\s+disable", text):
            violations.append(f"{local.as_posix()}: warning suppression in maintained code")
        if local.parts[0] == "Features" and not path.name.endswith(("Service.cs", "Registration.cs", "Models.cs")):
            owner = path.parent.relative_to(parent).as_posix()
            for name in set(re.findall(r"\b\w+Service\b", text)).intersection(services):
                action = services[name]
                if action["kind"] == "workflow" and action["directory"] != owner:
                    violations.append(f"{local.as_posix()}: {action['action']} entry point belongs to {action['directory']}")

    for name, paths in declarations.items():
        if len(paths) > 1:
            violations.append(f"{name}: duplicate model owners: {', '.join(paths)}")
    central_reg = project.get("registrationMode") == "central"
    feature_manager_path = parent / project.get("featureManager", "FeatureManager.cs")
    feature_manager_text = feature_manager_path.read_text(encoding="utf-8-sig") if central_reg and feature_manager_path.exists() else ""
    if central_reg:
        if not feature_manager_path.exists() or not re.search(r"\bAddFeatures\s*\(\s*this\s+IServiceCollection\s+services\s*\)", feature_manager_text):
            violations.append("FeatureManager.cs: missing AddFeatures(this IServiceCollection services)")
        if not re.search(r"\bAddFeatures\s*\(\s*\)", composition):
            violations.append("Composition root: missing AddFeatures() call")
    for action in project["actions"]:
        name, owner = action["action"], parent / action["directory"]
        if central_reg:
            if action["serviceType"] and action["serviceType"].split(".")[-1] not in feature_manager_text:
                violations.append(f"{name}: missing central FeatureManager registration")
        else:
            registration = owner / (name + "Registration.cs")
            if not registration.exists() or not re.search(r"\b" + action["registration"] + r"\s*\(", registration.read_text()):
                violations.append(f"{name}: missing explicit registration")
            if not re.search(r"\b" + action["registration"] + r"\s*\(\s*\)", composition):
                violations.append(f"{name}: missing composition-root registration")
        if not action["serviceType"]:
            continue
        expected = action["workflow"] + name + "Service"
        use_action_folder = action.get("actionFolder", project.get("layout") == "action-folder")
        action_dir = owner / name if use_action_folder else owner
        service, models = action_dir / (expected + ".cs"), owner / (action["workflow"] + "Models.cs")
        if not service.exists():
            violations.append(f"{name}: missing {expected}.cs in its owner")
            continue
        text = service.read_text(encoding="utf-8-sig")
        if "namespace " + action["namespace"] + ";" not in text:
            violations.append(f"{name}: incorrect service namespace")
        if not re.search(r"public\s+Result<" + name + r"Response>\s+" + name + r"\s*\(\s*" + name + r"Request\s+", text):
            violations.append(f"{name}: method, request, and Result response must use the action identifier")
        if re.search(r"\bMessageBox\b|using System.Windows.Forms|\b(?:Form|Control|DataGridView)\b", text):
            violations.append(f"{name}: service depends on presentation")
        for imported in re.findall(r"using\s+(" + re.escape(app) + r"\.Features\.[\w.]+)\s*;", text):
            if imported != action["namespace"]:
                violations.append(f"{name}: service imports another workflow: {imported}")
        for other in set(re.findall(r"\b\w+Service\b", text)).intersection(services):
            if other != expected:
                violations.append(f"{name}: service depends on another action service: {other}")
        if not models.exists():
            violations.append(f"{name}: missing consolidated {action['workflow']}Models.cs")
        else:
            model_source = models.read_text(encoding="utf-8-sig")
            if "namespace " + action["namespace"] + ";" not in model_source:
                violations.append(f"{name}: incorrect model owner")
            for suffix in ("Request", "Response"):
                if not re.search(r"\bsealed\s+record\s+" + name + suffix + r"\b", model_source):
                    violations.append(f"{name}: missing immutable {suffix}")
    for policy in project.get("domainPolicyOwners", []):
        file = parent / policy["file"]
        if not file.exists() or not re.search(r"\b(?:class|record)\s+" + policy["type"] + r"\b", file.read_text()):
            violations.append(f"{policy['type']}: missing workflow-owned policy")
    for registration in project.get("screenRegistrations", []):
        if central_reg:
            if registration["form"] not in feature_manager_text:
                violations.append(f"{registration['form']}: missing central screen registration")
        elif not (parent / registration["file"]).exists() or registration["method"] + "()" not in composition:
            violations.append(f"{registration['form']}: missing workflow screen registration")
        elif composition.index(registration["method"] + "()") > composition.index("Add" + registration["beforeAction"] + "Feature()"):
            violations.append(f"{registration['form']}: registration order changed")
    for form, owner in project["forms"].items():
        if not (parent / owner["directory"] / (form + ".cs")).exists():
            violations.append(f"{form}: starting screen is outside its owner")
    devcode = parent / "Shared/DevCode.cs"
    if devcode.exists():
        text = devcode.read_text(encoding="utf-8-sig")
        if "namespace Shared;" not in text or "public static class DevCode" not in text:
            violations.append("Incorrect Shared.DevCode extension container")
    xml = ET.parse(project_file)
    if xml.findtext(".//TargetFramework") != "net10.0-windows" or xml.findtext(".//UseWindowsForms") != "true":
        violations.append("Application must retain .NET 10 Windows Forms")
    if xml.findtext(".//NoWarn") or xml.findtext(".//WarningsNotAsErrors"):
        violations.append("Project-level warning suppression")
    for node in xml.iter("EmbeddedResource"):
        include = node.get("Include", "").replace("\\", "/")
        if "*" not in include and not (parent / include).is_file():
            violations.append(f"Missing embedded resource: {include}")
    resources = {node.get("Include", "").replace("\\", "/"): node for node in xml.iter("EmbeddedResource")}
    for identity in project.get("resourceIdentities", []):
        node = resources.get(identity["path"])
        if node is None or node.findtext("LogicalName") != identity["logicalName"] or node.findtext("DependentUpon") != identity["dependentUpon"]:
            violations.append(f"{identity['path']}: embedded-resource or designer identity changed")
    if re.search(r"\b(?:MediatR|Scrutor|AddMediatR|AddMediatr)\b", "\n".join(sources.values())):
        violations.append("Reflection-based feature dispatch")
    violations = sorted(set(violations))
    projects.append(dict(application=app, features=sorted(workflows), actionCount=len(project["actions"]),
                         sharedCapabilities=sorted({a["directory"] for a in project["actions"] if a["kind"] == "shared"}),
                         resultContract=(parent / "Shared/Result.cs").relative_to(ROOT).as_posix(),
                         explicitCompositionRoot=(parent / "Shared/AppServices.cs").relative_to(ROOT).as_posix(),
                         remainingLegacySqlFiles=sorted(set(legacy_sql)), remainingLegacyEntityFrameworkForms=sorted(set(legacy_ef)),
                         architectureViolations=violations, fullyMigrated=not legacy_sql and not legacy_ef and not violations))

coverage_violations = []
inventory_path = ROOT / "migration-projects.json"
if inventory_path.exists():
    registered = {p["application"] for p in MANIFEST["projects"]}
    for entry in json.loads(inventory_path.read_text()):
        if entry["name"] not in registered:
            coverage_violations.append(entry["name"] + ": build application has no declared owner")
    solution = ROOT / "WindowsFormsSystem.slnx"
    if solution.exists():
        build_paths = {str(p["project"]).replace("\\", "/") for p in json.loads(inventory_path.read_text())}
        for node in ET.parse(solution).iter("Project"):
            path = node.get("Path", "").replace("\\", "/")
            # Supporting infrastructure has no application menu workflows.
            if path in {
                "compatibility/LegacyReportSystem/LegacyReportSystem.csproj",
                "shared/TursoDatabase/TursoDatabase.csproj",
            }:
                continue
            if path not in build_paths:
                coverage_violations.append(path + ": solution application is absent from build inventory")
for violation in coverage_violations:
    print("COVERAGE " + violation)

report = dict(fullyMigrated=not coverage_violations and all(p["fullyMigrated"] for p in projects),
              coverageViolations=coverage_violations,
              checkedScope="Global workflow structure, action contracts, receiver helpers, and detected legacy SQL/EF presentation code. Runtime and interactive validation remain separate.", projects=projects)
(ROOT / "architecture/migration-status.json").write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
for project in projects:
    print(f"{project['application']}: {len(project['features'])} workflows, {project['actionCount']} actions, "
          f"{len(project['architectureViolations'])} violations; {len(project['remainingLegacySqlFiles'])} legacy SQL forms, "
          f"{len(project['remainingLegacyEntityFrameworkForms'])} legacy EF forms")
    for violation in project["architectureViolations"]:
        print("  " + violation)
print("All checked global architecture rules pass:", report["fullyMigrated"])
sys.exit(0 if report["fullyMigrated"] else 1)
