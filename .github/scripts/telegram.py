"""One HTML Telegram summary; optional HTML document. No third-party dependencies."""
import html
import json
import os
from pathlib import Path
import urllib.request
import uuid


def main():
    token, chat = os.getenv('TELEGRAM_BOT_TOKEN'), os.getenv('TELEGRAM_CHAT_ID')
    policy = os.getenv('NOTIFY_POLICY', 'always')
    if not token or not chat or policy == 'off':
        print('Telegram disabled or credentials unavailable.'); return
    path = Path('report/summary.json')
    data = json.loads(path.read_text(encoding='utf-8-sig')) if path.exists() else dict(status='Error', total=0, passed=0, failed=0, skipped=0, passed_rate=0, failed_rate=0, skipped_rate=0, duration=0, groups={}, failures=[], delta=None, bar='')
    if policy == 'failure' and data['status'] not in ('Error', 'Failed', 'Unstable'):
        return
    if policy == 'main-cron' and os.getenv('BRANCH') != 'main' and os.getenv('GITHUB_EVENT_NAME') != 'schedule':
        return
    if policy not in ('always', 'failure', 'main-cron'):
        print('Unknown Telegram policy; skipped.'); return
    esc = lambda value: html.escape(str(value))
    icons = {'Passed': '✅', 'Failed': '❌', 'Unstable': '⚠️', 'Error': '🚨'}
    text = f"<b>{icons[data['status']]} {data['status']}</b>\n"
    text += f"Pass {data['passed_rate']}% | Fail {data['failed_rate']}% | Skip {data['skipped_rate']}%\nTotal {data['total']} | Passed {data['passed']} | Failed {data['failed']} | Skipped {data['skipped']}\n{data['bar']}\nDuration: {data['duration']}s\n"
    delta = data['delta']
    text += 'Change: ' + ('N/A' if delta is None else f"{'↑' if delta >= 0 else '↓'} {abs(delta):.1f} pp") + '\n'
    for field in ('suite', 'browser'):
        for name, group in data['groups'].get(field, {}).items():
            text += f"{esc(name)}: pass {group['passed_rate']}%, fail {group['failed_rate']}%, skip {group['skipped_rate']}%\n"
    for key in ('BRANCH', 'COMMIT', 'AUTHOR', 'GITHUB_EVENT_NAME'):
        value = os.getenv(key, '')[:80]
        if key == 'COMMIT': value = value[:8]
        text += f'{key}: {esc(value)}\n'
    for row in data['failures'][:5]:
        text += f"• {esc(row['name'][:80])}: {esc(row['error'][:160])}\n"
    # Bound escaped HTML conservatively; truncate only complete failure lines.
    while len(text.encode('utf-16-le')) // 2 > 4000:
        text = text.rsplit('\n', 2)[0] + '\n'
    base = os.getenv('GITHUB_SERVER_URL', 'https://github.com') + '/' + os.getenv('GITHUB_REPOSITORY', '')
    run = base + '/actions/runs/' + os.getenv('GITHUB_RUN_ID', '')
    buttons = {'inline_keyboard': [[{'text': 'Open Run', 'url': run}, {'text': 'View Report / Artifacts', 'url': run + '#artifacts'}], [{'text': 'View Commit', 'url': base + '/commit/' + os.getenv('COMMIT', '')}]]}
    def send(method, payload, content_type='application/json'):
        try:
            request = urllib.request.Request(f'https://api.telegram.org/bot{token}/{method}', data=payload, headers={'Content-Type': content_type})
            with urllib.request.urlopen(request, timeout=30) as response:
                if not json.load(response).get('ok'): raise RuntimeError()
        except Exception:
            # Do not print exception URLs: they include the bot token.
            raise RuntimeError('Telegram request failed; details suppressed to protect credentials.') from None
    send('sendMessage', json.dumps(dict(chat_id=chat, text=text, parse_mode='HTML', reply_markup=buttons)).encode())
    document = Path('report/report.html')
    if os.getenv('SEND_DOCUMENT') == 'true' and document.exists():
        boundary = uuid.uuid4().hex
        payload = (f'--{boundary}\r\nContent-Disposition: form-data; name="chat_id"\r\n\r\n{chat}\r\n--{boundary}\r\nContent-Disposition: form-data; name="document"; filename="report.html"\r\nContent-Type: text/html\r\n\r\n'.encode() + document.read_bytes() + f'\r\n--{boundary}--\r\n'.encode())
        send('sendDocument', payload, 'multipart/form-data; boundary=' + boundary)


if __name__ == '__main__':
    main()
