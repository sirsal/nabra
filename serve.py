"""Preview the site on this PC only, with a working download button (the live site joins the parts the same way)."""
import http.server, json, os, sys
SITE = os.path.join(os.path.dirname(os.path.abspath(__file__)), "site")
class H(http.server.SimpleHTTPRequestHandler):
    def __init__(self, *a): super().__init__(*a, directory=SITE)
    def end_headers(self): self.send_header("Cache-Control", "no-cache"); super().end_headers()
    def do_GET(self):
        if not self.path.startswith("/download/"): return super().do_GET()
        dl = os.path.join(SITE, "dl"); info = json.load(open(os.path.join(dl, "info.json"), encoding="utf8"))
        self.send_response(200); self.send_header("Content-Type", "application/vnd.microsoft.portable-executable")
        self.send_header("Content-Disposition", 'attachment; filename="%s"' % info["name"]); self.send_header("Content-Length", str(info["size"])); self.end_headers()
        for p in info["parts"]: self.wfile.write(open(os.path.join(dl, os.path.basename(p)), "rb").read())
http.server.ThreadingHTTPServer(("127.0.0.1", int(sys.argv[1]) if len(sys.argv) > 1 else 5197), H).serve_forever()
