"""Regression checks for the structural mistakes the original action-folder audit missed."""
import json
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
import unittest


class ArchitectureAuditTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        (self.root / "tooling").mkdir()
        shutil.copy2(Path(__file__).with_name("audit_architecture.py"), self.root / "tooling/audit_architecture.py")
        self.parent = self.root / "TestApp"
        self.owner = self.parent / "Features/People/Members"
        self.owner.mkdir(parents=True)
        (self.parent / "Shared").mkdir()
        self.project = self.parent / "TestApp.csproj"
        self.project.write_text('<Project><PropertyGroup><TargetFramework>net10.0-windows</TargetFramework><UseWindowsForms>true</UseWindowsForms></PropertyGroup></Project>')
        self.service = self.owner / "MembersCreateMemberService.cs"
        self.service.write_text('namespace TestApp.Features.People.Members; public sealed class MembersCreateMemberService { public Result<CreateMemberResponse> CreateMember(CreateMemberRequest request) { return Result<CreateMemberResponse>.Error("This record already exists"); } }')
        (self.owner / "MembersModels.cs").write_text('namespace TestApp.Features.People.Members;\npublic sealed record CreateMemberRequest;\npublic sealed record CreateMemberResponse;\n')
        (self.owner / "CreateMemberRegistration.cs").write_text('public static class CreateMemberRegistration { public static void AddCreateMemberFeature() {} }')
        (self.parent / "Shared/AppServices.cs").write_text('services.AddCreateMemberFeature();')
        manifest = {"projects": [{"application": "TestApp", "project": "TestApp/TestApp.csproj", "forms": {}, "actions": [{"action": "CreateMember", "group": "People", "workflow": "Members", "directory": "Features/People/Members", "kind": "workflow", "namespace": "TestApp.Features.People.Members", "serviceType": "TestApp.Features.People.Members.MembersCreateMemberService", "registration": "AddCreateMemberFeature"}]}]}
        (self.root / "architecture").mkdir()
        (self.root / "architecture/workflow-ownership.json").write_text(json.dumps(manifest))

    def audit(self):
        return subprocess.run([sys.executable, str(self.root / "tooling/audit_architecture.py")], capture_output=True, text=True)

    def test_complete_workflow_passes_with_record_word_in_failure_message(self):
        result = self.audit()
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)

    def test_action_subfolder_is_rejected(self):
        destination = self.owner / "Create"
        destination.mkdir()
        self.service.rename(destination / self.service.name)
        result = self.audit()
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("expected flat", result.stdout)

    def test_generic_execute_method_is_rejected(self):
        self.service.write_text(self.service.read_text().replace(" CreateMember(", " Execute("))
        result = self.audit()
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("action identifier", result.stdout)

    def test_legacy_static_helper_is_rejected(self):
        self.service.write_text(self.service.read_text().replace("return Result", "Sql.Read(connection, sql); return Result"))
        result = self.audit()
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("Shared.DevCode", result.stdout)

    def test_cross_workflow_service_import_is_rejected(self):
        self.service.write_text("using TestApp.Features.Stock.Items;\n" + self.service.read_text())
        result = self.audit()
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("imports another workflow", result.stdout)

    def test_private_screen_state_can_have_the_same_local_type_name(self):
        for name in ("Purchase", "Sale"):
            (self.owner / (name + ".cs")).write_text(f"public partial class {name} {{ private sealed record DraftLine(int Id); }}")
        result = self.audit()
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)

    def test_missing_resource_is_rejected(self):
        self.project.write_text(self.project.read_text().replace("</Project>", '<ItemGroup><EmbeddedResource Include="Missing.resx" /></ItemGroup></Project>'))
        result = self.audit()
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("Missing embedded resource", result.stdout)

    def test_changed_resource_identity_is_rejected(self):
        (self.owner / "MemberForm.resx").write_text("<root />")
        self.project.write_text(self.project.read_text().replace("</Project>", '<ItemGroup><EmbeddedResource Include="Features/People/Members/MemberForm.resx"><LogicalName>Renamed.resources</LogicalName></EmbeddedResource></ItemGroup></Project>'))
        path = self.root / "architecture/workflow-ownership.json"
        manifest = json.loads(path.read_text())
        manifest["projects"][0]["resourceIdentities"] = [{"path": "Features/People/Members/MemberForm.resx", "logicalName": "TestApp.MemberForm.resources", "dependentUpon": None}]
        path.write_text(json.dumps(manifest))
        result = self.audit()
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("identity changed", result.stdout)

    def test_new_service_requires_an_explicit_owner(self):
        (self.owner / "MembersDeleteMemberService.cs").write_text("public sealed class MembersDeleteMemberService {}")
        result = self.audit()
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("no declared owner", result.stdout)


    def test_build_inventory_cannot_omit_application_ownership(self):
        (self.root / "migration-projects.json").write_text(json.dumps([
            {"name": "TestApp", "project": "TestApp/TestApp.csproj"},
            {"name": "MissingApp", "project": "MissingApp/MissingApp.csproj"}
        ]))
        result = self.audit()
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("MissingApp", result.stdout)

    def test_optional_cancellation_does_not_change_action_contract(self):
        self.service.write_text(self.service.read_text().replace(
            "CreateMemberRequest request)",
            "CreateMemberRequest request, CancellationToken cancellationToken = default)"))
        result = self.audit()
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)


if __name__ == "__main__":
    unittest.main()
