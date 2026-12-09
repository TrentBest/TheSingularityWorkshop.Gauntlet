from pathlib import Path
from html.parser import HTMLParser

SITE = Path("site")

class PageContract(HTMLParser):
    def __init__(self):
        super().__init__()
        self.has_title = False
        self.has_h1 = False
        self.links = []
        self.stage_buttons = []
        self.ids = set()
        self.has_noscript = False
        self.external_scripts = []

    def handle_starttag(self, tag, attrs):
        attrs = dict(attrs)
        if tag == "title":
            self.has_title = True
        if tag == "h1":
            self.has_h1 = True
        if tag == "a" and attrs.get("href"):
            self.links.append(attrs["href"])
        if attrs.get("id"):
            self.ids.add(attrs["id"])
        if tag == "noscript":
            self.has_noscript = True
        if tag == "button" and attrs.get("data-stage"):
            self.stage_buttons.append(attrs)
        if tag == "script" and attrs.get("src"):
            self.external_scripts.append(attrs["src"])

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


machine_page = SITE / "dependency-machine.html"
if machine_page.exists():
    machine = PageContract()
    machine.feed(machine_page.read_text(encoding="utf-8"))
    stage_ids = [button.get("data-stage") for button in machine.stage_buttons]
    if len(stage_ids) != 6 or len(set(stage_ids)) != 6:
        raise SystemExit("Dependency Machine must expose six uniquely identified stage controls")
    if any(button.get("type") != "button" or button.get("aria-pressed") != "false" for button in machine.stage_buttons):
        raise SystemExit("Dependency Machine stage controls must be semantic buttons with an initial aria-pressed state")
    required_inspector_ids = {
        "inspect-name", "inspect-role", "inspect-upstream",
        "inspect-candidate", "inspect-detail"
    }
    if not required_inspector_ids.issubset(machine.ids):
        raise SystemExit("Dependency Machine stage inspector is missing required accessible readouts")
    if not machine.has_noscript:
        raise SystemExit("Dependency Machine must retain a no-script explanatory fallback")
    if machine.external_scripts:
        raise SystemExit("Dependency Machine must not load remote scripts")

print(f"Validated {len(pages)} Pages documents and their local links")
