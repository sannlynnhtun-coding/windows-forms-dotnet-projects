"""Collection identity, search and planned-path contract checks.

Unique ordered IDs 1–100; verbatim matrix title; category/range must agree; implemented project required for In progress/Accepted.
"""
import importlib.util
import json
from pathlib import Path
import re
import unittest

ROOT = Path(__file__).resolve().parents[1]


def load_checker():
    path = ROOT / "tooling/validate_collection.py"
    if not path.exists():
        raise AssertionError("Collection checker is not implemented")
    spec = importlib.util.spec_from_file_location("collection_checker", path)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


def planned_entries():
    content = (ROOT / "specs/001-winforms-app-collection/capability-matrix.md").read_text(encoding="utf-8")
    entries = []
    category = 0
    for line in content.splitlines():
        if line.startswith("## M"):
            category += 1
        if re.match(r"^\| \d+ \|", line):
            values = [x.strip() for x in line.split("|")[1:-1]]
            entries.append(dict(id=int(values[0]), exactTitle=values[1], categoryId=category,
                milestone="M" + str(category), plannedHost="PlannedSystem", implementedHost=None,
                workflow=None, entryAction=None, projectPath=None, instructionsPath=None,
                status="Planned", blockedReason=None, evidencePaths=[], reuseReference=None))
    return dict(schemaVersion=1, titles=entries)


class CollectionTests(unittest.TestCase):
    def test_all_planned_entries_allow_missing_implementation(self):
        checker = load_checker()
        self.assertEqual(checker.validate(planned_entries(), ROOT), [])

    def test_title_identity_and_category_are_authoritative(self):
        checker = load_checker()
        data = planned_entries()
        data["titles"][0]["exactTitle"] = "Wrong title"
        self.assertTrue(checker.validate(data, ROOT))
        data = planned_entries()
        data["titles"][0]["categoryId"] = 2
        self.assertTrue(checker.validate(data, ROOT))
        data["titles"].pop()
        self.assertTrue(checker.validate(data, ROOT))

    def test_numeric_and_text_lookup(self):
        checker = load_checker()
        data = planned_entries()
        self.assertEqual([x["id"] for x in checker.find(data, "1")], [1])
        self.assertEqual([x["id"] for x in checker.find(data, "supermarket")], [1])
        self.assertEqual(checker.find(data, "999"), [])
        self.assertIn("Planned", checker.render(data))
        self.assertNotIn("](../None)", checker.render(data))

    def test_category_counts_unsupported_version_and_missing_project(self):
        checker = load_checker()
        data = planned_entries()
        counts = [sum(1 for x in data["titles"] if x["categoryId"] == c) for c in range(1, 8)]
        self.assertEqual(counts, [20, 15, 10, 15, 15, 15, 10])

        bad_version = planned_entries()
        bad_version["schemaVersion"] = 99
        self.assertTrue(checker.validate(bad_version, ROOT))

        missing_proj = planned_entries()
        missing_proj["titles"][0]["status"] = "In progress"
        missing_proj["titles"][0]["projectPath"] = None
        self.assertTrue(checker.validate(missing_proj, ROOT))


if __name__ == "__main__":
    unittest.main()
