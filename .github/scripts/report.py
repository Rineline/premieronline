"""Standard-library TRX reporting; never publish raw test stdout or attachments."""
import base64
import html
import io
import json
import os
from pathlib import Path
import sys
import urllib.request
import xml.etree.ElementTree as ET
import zipfile
from collections import defaultdict
from datetime import datetime

NS = {'t': 'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'}
SECRET_KEYS = ('WP_USER', 'WP_APP_PASSWORD')


def redact(text):
    values = [os.getenv(k, '') for k in SECRET_KEYS]
    if values[0] and values[1]:
        values.append(base64.b64encode(f'{values[0]}:{values[1]}'.encode()).decode())
    for value in sorted(filter(None, values), key=len, reverse=True):
        text = text.replace(value, '[REDACTED]')
    return text


def sanitize():
    for path in Path('TestResults').rglob('*.trx'):
        root = ET.parse(path).getroot()
        # Drop stdout, stderr, stack traces and attachment paths (can contain credentials).
        for parent in root.iter():
            for child in list(parent):
                if child.tag.split('}')[-1] in ('StdOut', 'StdErr', 'StackTrace', 'ResultFiles', 'CollectorDataEntries'):
                    parent.remove(child)
        target = Path('safe-results') / path.relative_to('TestResults')
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_text(redact(ET.tostring(root, encoding='unicode')), encoding='utf-8')
    # Binary recordings cannot be reliably redacted. Explicit opt-in for synthetic accounts only.
    if os.getenv('CAPTURE_DIAGNOSTICS') == 'true':
        import shutil
        for path in Path('TestResults').rglob('*'):
            if path.suffix in ('.zip', '.png', '.webm'):
                target = Path('safe-results/diagnostics') / path.relative_to('TestResults')
                target.parent.mkdir(parents=True, exist_ok=True)
                shutil.copyfile(path, target)


def stats(rows):
    counts = {k: sum(r['outcome'] == k for r in rows) for k in ('passed', 'failed', 'skipped')}
    counts['total'] = len(rows)
    for k in ('passed', 'failed', 'skipped'):
        counts[k + '_rate'] = round(100 * counts[k] / len(rows), 1) if rows else 0.0
    return counts


def seconds(value):
    parts = value.split(':')
    return sum(float(v) * 60 ** i for i, v in enumerate(reversed(parts))) if value else 0


def api(url):
    request = urllib.request.Request(url, headers={'Authorization': 'Bearer ' + os.environ['GH_TOKEN'], 'Accept': 'application/vnd.github+json'})
    return urllib.request.urlopen(request, timeout=20).read()


def previous(key):
    if not os.getenv('GH_TOKEN'):
        return None
    base = f"https://api.github.com/repos/{os.getenv('GITHUB_REPOSITORY')}"
    try:
        runs = json.loads(api(base + '/actions/workflows/playwright-tests.yml/runs?status=completed&per_page=50'))['workflow_runs']
        for run in runs:
            if str(run['id']) == os.getenv('GITHUB_RUN_ID') or run['head_branch'] != os.getenv('BRANCH'):
                continue
            artifacts = json.loads(api(base + f"/actions/runs/{run['id']}/artifacts"))['artifacts']
            for artifact in artifacts:
                if artifact['name'] != 'test-report' or artifact['expired']:
                    continue
                with zipfile.ZipFile(io.BytesIO(api(artifact['archive_download_url']))) as archive:
                    old = json.loads(archive.read('summary.json'))
                if old['compatibility'] == key and old['total'] and old['status'] != 'Error':
                    return old['passed_rate']
    except Exception:
        print('Previous compatible report unavailable; comparison omitted.')
    return None


def generate():
    rows, warnings, starts, ends = [], [], [], []
    for path in Path('collected').rglob('*.trx'):
        try:
            root = ET.parse(path).getroot()
            definitions = {n.attrib['id']: n.find('t:TestMethod', NS).attrib for n in root.findall('t:TestDefinitions/t:UnitTest', NS)}
            suite = 'API' if 'API-none' in str(path) else 'UI'
            browser = next((b for b in ('chromium', 'firefox', 'webkit') if b in str(path)), 'none')
            times = root.find('t:Times', NS)
            if times is not None:
                starts.append(datetime.fromisoformat(times.attrib['start'].replace('Z', '+00:00')))
                ends.append(datetime.fromisoformat(times.attrib['finish'].replace('Z', '+00:00')))
            for result in root.findall('t:Results/t:UnitTestResult', NS):
                method = definitions.get(result.get('testId'), {})
                cls = method.get('className', 'Unknown').split(',')[0]
                outcome = result.get('outcome', '')
                outcome = 'passed' if outcome == 'Passed' else 'skipped' if outcome in ('NotExecuted', 'Inconclusive', 'Skipped', 'Pending') else 'failed'
                message = result.findtext('t:Output/t:ErrorInfo/t:Message', '', NS)
                folder = 'WorldPressApi' if suite == 'API' else 'Bdd' if '.Bdd.' in cls else 'DemoQaTests' if any(x in cls for x in ('RegistrationFormTests', 'WebTablesTests')) else 'Tests'
                rows.append(dict(name=result.get('testName', '')[:250], cls=cls, folder=folder, suite=suite, browser=browser, outcome=outcome, seconds=seconds(result.get('duration', '')), error=message[:200]))
        except (ET.ParseError, ValueError, KeyError):
            warnings.append(f'Invalid TRX: {path.name}')
    expected = ({'API'} if os.getenv('SUITE') == 'API' else {'UI'} if os.getenv('SUITE') == 'UI' else {'UI', 'API'})
    browsers = ['chromium'] if os.getenv('BROWSER_MODE') == 'chromium' else ['chromium', 'firefox', 'webkit']
    for suite in expected:
        for browser in (['none'] if suite == 'API' else browsers):
            if not any(r['suite'] == suite and r['browser'] == browser for r in rows):
                warnings.append(f'Missing results: {suite}/{browser}')
    result = stats(rows)
    result['status'] = 'Error' if not rows or warnings or (os.getenv('JOB_RESULT') != 'success' and not result['failed']) else 'Failed' if result['failed'] else 'Unstable' if result['skipped'] else 'Passed'
    result['compatibility'] = {k: os.getenv(k, '') for k in ('BRANCH', 'TEST_ENV', 'SUITE', 'BROWSER_MODE', 'GITHUB_EVENT_NAME')}
    result['duration'] = round((max(ends) - min(starts)).total_seconds(), 2) if starts else 0
    result['average'] = round(sum(r['seconds'] for r in rows) / len(rows), 2) if rows else 0
    result['warnings'] = warnings
    result['job_result'] = os.getenv('JOB_RESULT', 'unknown')
    result['delta'] = None
    old = previous(result['compatibility'])
    if old is not None and rows:
        result['delta'] = round(result['passed_rate'] - old, 1)
    result['groups'] = {}
    for field in ('suite', 'browser', 'folder', 'cls'):
        groups = defaultdict(list)
        for row in rows:
            groups[row[field]].append(row)
        result['groups'][field] = {name: stats(items) for name, items in sorted(groups.items())}
    result['failures'] = [r for r in rows if r['outcome'] == 'failed']
    result['slowest'] = sorted(rows, key=lambda r: r['seconds'], reverse=True)[:5]
    result['bar'] = '🟩' * round(result['passed_rate'] / 10) + '🟥' * (10 - round(result['passed_rate'] / 10))
    def safe(value):
        return html.escape(str(value)).replace('|', '&#124;').replace('\n', ' ')
    lines = [f"# {result['status']}", ' | '.join(safe(os.getenv(k, '')[:100]) for k in ('BRANCH', 'COMMIT', 'AUTHOR', 'GITHUB_EVENT_NAME')),  f"{result['bar']} {result['passed_rate']}%", f"Jobs: {result['job_result']}; wall time: {result['duration']}s; average test: {result['average']}s", f"Pass rate change: {result['delta'] if result['delta'] is not None else 'N/A'} pp"]
    def table(title, groups):
        lines.extend(['', '## ' + title, '', '| Group | Total | Passed | Failed | Skipped | Pass % | Fail % | Skip % |', '|---|---:|---:|---:|---:|---:|---:|---:|'])
        for name, v in groups.items():
            lines.append('| ' + safe(name) + ' | ' + ' | '.join(str(v[k]) for k in ('total', 'passed', 'failed', 'skipped', 'passed_rate', 'failed_rate', 'skipped_rate')) + ' |')
    table('Overall', {'All': result})
    for field, groups in result['groups'].items():
        table(field, groups)
    lines.extend(['', '## Failures', ''])
    lines.extend(f"- {safe(r['name'])}: {safe(r['error'])}" for r in result['failures'])
    lines.extend(['', '## Slowest tests', ''])
    lines.extend(f"- {safe(r['name'])} ({r['browser']}): {r['seconds']:.2f}s" for r in result['slowest'])
    lines.extend(['', 'Missing TRX / zero tests means Error. Fork PRs intentionally build only.'] if not rows else [])
    lines.extend(safe(w) for w in warnings)
    output = Path('report'); output.mkdir(exist_ok=True)
    (output / 'summary.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
    markdown = '\n'.join(lines)
    (output / 'summary.md').write_text(markdown, encoding='utf-8')
    # Convert the report's controlled Markdown subset to HTML, retaining escaped user data.
    body, in_table = [], False
    for line in lines:
        if line.startswith('|'):
            if not in_table:
                body.append('<table border="1">'); in_table = True
            if line.startswith('|---'):
                continue
            body.append('<tr>' + ''.join('<td>' + cell.strip() + '</td>' for cell in line.strip('|').split('|')) + '</tr>')
        else:
            if in_table:
                body.append('</table>'); in_table = False
            body.append('<p>' + line + '</p>')
    if in_table:
        body.append('</table>')
    (output / 'report.html').write_text('<!doctype html><meta charset="utf-8"><title>Test report</title>' + '\n'.join(body), encoding='utf-8')
    if os.getenv('GITHUB_STEP_SUMMARY'):
        with open(os.environ['GITHUB_STEP_SUMMARY'], 'a', encoding='utf-8') as stream:
            stream.write(markdown)


if __name__ == '__main__':
    sanitize() if sys.argv[1:] == ['sanitize'] else generate()
