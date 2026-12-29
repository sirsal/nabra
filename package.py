"""Puts NabraSetup.exe (built by setup.cmd) into the website, zipped so browsers don't block it
with "virus detected" (unsigned installer). The site serves one file, NabraSetup.zip, that unzips
to NabraSetup.exe. Run: python package.py [Nabra.exe] [NabraSetup.exe]
Then publish with: python publish.py"""
import hashlib, io, json, os, re, sys, zipfile
H = os.path.dirname(os.path.abspath(__file__)); exe = sys.argv[1] if len(sys.argv) > 1 else os.path.join(H, "Nabra.exe")
DRIVER = "38cad6d4432b52d5bb9409d9ad03b72fdffc4ada4cd3a48fbeca1a2752a8518a"; SETUP = "NabraSetup.exe"; NAME = "NabraSetup.zip"; PART = 20 << 20
drv = os.path.join(H, "driver", "USBip-0.9.8.1-x64.exe"); assert hashlib.sha256(open(drv, "rb").read()).hexdigest() == DRIVER
dl = os.path.join(H, "site", "dl"); os.makedirs(dl, exist_ok=True); z = sys.argv[2] if len(sys.argv) > 2 else os.path.join(H, SETUP)
se = open(z, "rb").read()  # the installer exe built by setup.cmd
for f, w in ((exe, "Nabra.exe"), (drv, "the driver")): assert open(f, "rb").read() in se, "the installer holds a different copy of " + w + "; run setup.cmd again"
buf = io.BytesIO()  # one download: unzip -> NabraSetup.exe, then run it normally
with zipfile.ZipFile(buf, "w", zipfile.ZIP_DEFLATED) as Z: Z.writestr(SETUP, se)
b = buf.getvalue(); sha = hashlib.sha256(b).hexdigest()
for f in os.listdir(dl):
    if re.fullmatch(r"part\d+-[0-9a-f]{8}\.bin|info\.json", f): os.remove(os.path.join(dl, f))
parts = []
for i in range(0, len(b), PART):
    n = "part%d-%s.bin" % (i // PART, sha[:8]); open(os.path.join(dl, n), "wb").write(b[i:i + PART]); parts.append(n)
json.dump({"name": NAME, "size": len(b), "sha256": sha, "version": re.search(r'AssemblyVersion\("(\d+\.\d+\.\d+)', open(os.path.join(H, "src", "UI.cs"), encoding="utf8").read()).group(1), "exe": hashlib.sha256(open(exe, "rb").read()).hexdigest(), "parts": parts}, open(os.path.join(dl, "info.json"), "w"))
open(os.path.join(H, "site", "LICENSE.txt"), "wb").write(open(os.path.join(H, "LICENSE.txt"), "rb").read())
mb = str(round(len(b) / 1e6))
for p in ("index.html", "main.js"):
    q = os.path.join(H, "site", p); s = open(q, encoding="utf8").read()
    s = re.sub(r"@SIZE@|\d+(?= MB, no account| ميغابايت، بدون)", mb, s); s = re.sub(r'(<code dir="ltr">)[^<]*', r"\g<1>" + sha, s); open(q, "w", encoding="utf8", newline="\n").write(s)
print(NAME, len(b), sha, parts)
import voices; voices.run(exe)  # the voice test on the site must always be the same as the app
