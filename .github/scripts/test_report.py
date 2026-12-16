"""Run with: python -m unittest discover -s .github/scripts -p 'test_*.py'."""
import contextlib
import importlib.util
import json
import os
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

spec = importlib.util.spec_from_file_location('ci_report', Path(__file__).with_name('report.py'))
report = importlib.util.module_from_spec(spec)
spec.loader.exec_module(report)


class ReportTests(unittest.TestCase):
    @contextlib.contextmanager
    def workspace(self):
        previous = Path.cwd()
        with tempfile.TemporaryDirectory() as directory:
            os.chdir(directory)
            try:
                with patch.dict(os.environ, {'SUITE': 'API', 'BROWSER_MODE': 'chromium', 'JOB_RESULT': 'success', 'GH_TOKEN': '', 'GITHUB_STEP_SUMMARY': ''}):
                    yield
            finally:
                os.chdir(previous)

    def test_missing_results_are_error(self):
        with self.workspace():
            report.generate()
            data = json.loads(Path('report/summary.json').read_text(encoding='utf-8'))
            self.assertEqual((data['status'], data['total']), ('Error', 0))
            self.assertTrue(data['warnings'])

    def test_rates_escaping_redaction_and_durations(self):
        with self.workspace(), patch.dict(os.environ, {'WP_APP_PASSWORD': 'secret-value'}):
            source = Path('TestResults/API-none/results.trx')
            source.parent.mkdir(parents=True)
            source.write_text('''<TestRun xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010">
<Times start="2026-01-01T01:00:00Z" finish="2026-01-01T01:00:10Z"/>
<Results>
<UnitTestResult testName="ok" outcome="Passed" duration="00:00:02"/>
<UnitTestResult testName="bad &lt;x&gt;" outcome="Failed" duration="00:00:04"><Output><StdOut>secret-value</StdOut><ErrorInfo><Message>secret-value &lt;script&gt;</Message><StackTrace>secret-value</StackTrace></ErrorInfo></Output></UnitTestResult>
<UnitTestResult testName="skip" outcome="NotExecuted" duration="00:00:00"/>
</Results></TestRun>''', encoding='utf-8')
            report.sanitize()
            clean = Path('safe-results/API-none/results.trx').read_text(encoding='utf-8')
            self.assertNotIn('secret-value', clean)
            self.assertNotIn('StdOut', clean)
            target = Path('collected/API-none'); target.mkdir(parents=True)
            (target / 'results.trx').write_text(clean, encoding='utf-8')
            report.generate()
            data = json.loads(Path('report/summary.json').read_text(encoding='utf-8'))
            self.assertEqual(data['status'], 'Failed')
            self.assertEqual(data['passed_rate'], 33.3)
            self.assertEqual(data['duration'], 10)
            self.assertEqual(data['average'], 2)
            rendered = Path('report/report.html').read_text(encoding='utf-8')
            self.assertIn('&lt;script&gt;', rendered)
            self.assertNotIn('<script>', rendered)


if __name__ == '__main__':
    unittest.main()
