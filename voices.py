"""Copies the voices of the built app into the website, so the voice test is always the same as the app.
Run: python voices.py <Nabra.exe>   (package.py runs it too)"""
import json, os, re, shutil, subprocess, sys
HERE = os.path.dirname(os.path.abspath(__file__)); SITE = os.path.join(HERE, "site")
PS = """$a=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes($env:NABRA_EXE));$t=$a.GetType('Nabra.Preset');$all=$t.GetMethod('BuiltIn').Invoke($null,@())
$l=$all|Where-Object{$t.GetMethod('Listed').Invoke($null,[object[]]@($_.PSObject.BaseObject))}
[Console]::OutputEncoding=[Text.Encoding]::UTF8;ConvertTo-Json -Compress -Depth 4 @($l)"""

def rounded(v):
    return round(v, 4) if isinstance(v, float) else [rounded(x) for x in v] if isinstance(v, list) else v

def put(path, pattern, text):
    t = open(path, encoding="utf8").read(); n, k = re.subn(pattern, lambda m: text, t, flags=re.S)
    if k != 1: raise SystemExit("place not found in " + path)
    if n != t: open(path, "w", encoding="utf8", newline="").write(n)

def run(exe):
    r = subprocess.run(["powershell", "-NoProfile", "-Command", PS], capture_output=True, text=True, encoding="utf8", env={**os.environ, "NABRA_EXE": os.path.abspath(exe)}, timeout=60)
    voices = json.loads(r.stdout) if r.returncode == 0 and r.stdout.strip() else None
    if not voices: raise SystemExit("could not read the voices: " + r.stderr[-400:])
    words = {l.split("\t")[0]: l.rstrip("\n").split("\t")[1] for l in open(os.path.join(HERE, "src", "lang.txt"), encoding="utf8") if "\t" in l}
    about = dict(re.findall(r'\{"([^"]+)","([^"]+)"\}', re.search(r"about=new Dictionary<string,string>\{(.*?)\};", open(os.path.join(HERE, "src", "Pages.cs"), encoding="utf8").read(), re.S).group(1)))
    out = {p["Name"]: {k: rounded(v) for k, v in p.items() if k not in ("Name", "From", "Rows")} for p in voices}
    names = [[p["Name"], about[p["Name"]], words[p["Name"]], words[about[p["Name"]]], 1 if p["Fun"] else 0] for p in voices]
    j = lambda x: json.dumps(x, ensure_ascii=False, separators=(",", ":"))
    icons = open(os.path.join(SITE, "main.js"), encoding="utf8").read(); lost = [n[0] for n in names if '"%s":["#' % n[0] not in icons]
    if lost: raise SystemExit("no icon in site/main.js for: " + ", ".join(lost))
    put(os.path.join(SITE, "voice.js"), r"const PRESETS=\{.*?\};\n", "const PRESETS=" + j(out) + ";\n")
    put(os.path.join(SITE, "main.js"), r"VOICES=\[\[.*?\]\];", "VOICES=" + j(names) + ";")
    shutil.copyfile(os.path.join(HERE, "src", "voice.bin"), os.path.join(SITE, "voice.bin"))
    print(len(names), "voices copied from the app")

if __name__ == "__main__": run(sys.argv[1])
