"""Runtime metadata checks without launching desktop applications."""
import importlib.util
from pathlib import Path
import unittest


class RuntimeProfileTests(unittest.TestCase):
    def module(self):
        path = Path(__file__).resolve().parents[1] / "validate_runtime.py"
        spec = importlib.util.spec_from_file_location("runtime_profiles", path)
        module = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(module)
        return module

    def test_profile_helpers_are_import_safe(self):
        # Current legacy script lacks a main guard; detect before importing it.
        source = (Path(__file__).resolve().parents[1] / "validate_runtime.py").read_text()
        self.assertIn('if __name__ == "__main__":', source)
        module = self.module()
        self.assertEqual(module.modes_for({"name": "Test"}),
                         ["resources", "startup", "--database-config", "--dataset-xml", "--feature-tests"])

    def test_practice_profile_is_explicit(self):
        source = (Path(__file__).resolve().parents[1] / "validate_runtime.py").read_text()
        self.assertIn('def modes_for(', source)
        module = self.module()
        self.assertEqual(module.startup_for({"startupForm": "App.Features.Home.Start"}, "invalid regex"),
                         "App.Features.Home.Start")
        self.assertNotIn("--dataset-xml", module.modes_for({"name": "App", "validationProfile": "practice"}))
        self.assertIn("--practice-config", module.modes_for({"name": "App", "validationProfile": "practice"}))
        self.assertEqual(module.output_for(Path("App"), {"runtimeIdentifier": "win-x86"}),
                         Path("App/bin/Release/net10.0-windows/win-x86"))


if __name__ == "__main__":
    unittest.main()
