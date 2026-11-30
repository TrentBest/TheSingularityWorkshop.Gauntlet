from pathlib import Path
from html.parser import HTMLParser

SITE = Path("site")
ENTRY = SITE / "index.html"

class PageContract(HTMLParser):
    def __init__(self):
        super().__init__()
        self.has_title = False
        self.has_h1 = False
        self.links = []

    def handle_starttag(self, tag, attrs):
        attrs = dict(attrs)
        if tag == "title":
            self.has_title = True
        if tag == "h1":
            self.has_h1 = True
        if tag == "a" and attrs.get("href"):
            self.links.append(attrs["href"])

if not ENTRY.is_file():
    raise SystemExit("Pages entry point site/index.html is missing")

parser = PageContract()
parser.feed(ENTRY.read_text(encoding="utf-8"))
if not parser.has_title or not parser.has_h1:
    raise SystemExit("Pages entry point must contain title and h1 elements")
if not parser.links:
    raise SystemExit("Pages entry point must contain navigable links")
for href in parser.links:
    if href.startswith(("https://", "http://", "#", "mailto:")):
        continue
    target = (SITE / href.split("#", 1)[0]).resolve()
    if not target.is_relative_to(SITE.resolve()):
        raise SystemExit(f"Local link escapes site root: {href}")
    if not target.exists():
        raise SystemExit(f"Broken local link: {href}")
print(f"Validated {ENTRY} ({len(parser.links)} links)")
