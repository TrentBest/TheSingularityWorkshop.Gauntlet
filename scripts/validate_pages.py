from pathlib import Path
from html.parser import HTMLParser

SITE = Path("site")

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

pages = sorted(SITE.rglob("*.html"))
if not pages:
    raise SystemExit("Pages site contains no HTML documents")

for page in pages:
    parser = PageContract()
    parser.feed(page.read_text(encoding="utf-8"))
    if not parser.has_title or not parser.has_h1:
        raise SystemExit(f"{page} must contain title and h1 elements")
    if not parser.links:
        raise SystemExit(f"{page} must contain navigable links")
    for href in parser.links:
        if href.startswith(("https://", "http://", "#", "mailto:")):
            continue
        target = (page.parent / href.split("#", 1)[0]).resolve()
        if not target.is_relative_to(SITE.resolve()):
            raise SystemExit(f"Local link escapes site root: {page}: {href}")
        if not target.exists():
            raise SystemExit(f"Broken local link: {page}: {href}")

print(f"Validated {len(pages)} Pages documents and their local links")
