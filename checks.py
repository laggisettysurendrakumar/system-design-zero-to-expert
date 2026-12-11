from pathlib import Path
import re
import sys

sys.path.insert(0, "hands-on-labs/capacity")
from size import per_zone

pages = list(Path(".").rglob("*.md"))
for page in pages:
    body = page.read_text()
    assert body.startswith("# "), page
    assert body.count("```") % 2 == 0, page
    for link in re.findall(r"\]\(([^)]+)\)", body):
        if not link.startswith("https://"):
            assert (page.parent / link).is_file(), (page, link)

assert per_zone(1620, 120, 3, .7) == 10
assert per_zone(1620, 90, 3, .7) == 13
assert per_zone(1681, 120, 3, .7) == 11
try:
    per_zone(1620, 120, 1, .7)
except ValueError:
    pass
else:
    raise AssertionError("Single-zone input accepted")
print(f"Checked {len(pages)} Markdown files and four capacity cases")
