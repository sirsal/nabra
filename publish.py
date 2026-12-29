"""Puts the site folder on Cloudflare Pages. Run: python publish.py
Only the "site" folder is uploaded. Nothing is sent when nothing changed since the last upload."""
import hashlib, os, subprocess, sys
HERE = os.path.dirname(os.path.abspath(__file__)); SITE = os.path.join(HERE, "site"); STATE = os.path.join(HERE, "published.txt")
CLI = os.path.expanduser("~") + r"\tools\wrangler\node_modules\wrangler\bin\wrangler.js"; PROJECT = "nabra-audio"

def mark():
    h = hashlib.sha1()
    for d, dirs, fs in os.walk(SITE):
        dirs.sort()
        for f in sorted(fs):
            p = os.path.join(d, f); h.update(os.path.relpath(p, SITE).encode()); h.update(open(p, "rb").read())
    return h.hexdigest()

def publish(force=False):
    _publish(force)

def _publish(force):
    m = mark()
    if not force and os.path.exists(STATE) and open(STATE).read() == m: print("live site: already up to date"); return
    r = subprocess.run(["node", CLI, "pages", "deploy", SITE, "--project-name", PROJECT, "--branch", "main", "--commit-dirty=true"], cwd=os.path.dirname(CLI), stdin=subprocess.DEVNULL,
        capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=600, env={**os.environ, "CI": "1", "WRANGLER_SEND_METRICS": "false"}, creationflags=0x08000000)
    print((r.stdout + r.stderr)[-900:])
    if r.returncode: raise RuntimeError("publishing failed; the live site keeps its last version")
    open(STATE, "w").write(m); print("live site: updated")

if __name__ == "__main__": sys.stdout.reconfigure(encoding="utf-8"); publish("--force" in sys.argv)
