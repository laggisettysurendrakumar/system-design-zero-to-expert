"""Run a deterministic two-page read while another hold enters the list."""
import sqlite3
from pathlib import Path

PAGE = """
    SELECT created_at, id FROM holds
    WHERE tenant = ?
    ORDER BY created_at DESC, id DESC LIMIT 2
"""
AFTER = """
    SELECT created_at, id FROM holds
    WHERE tenant = ? AND (created_at, id) < (?, ?)
    ORDER BY created_at DESC, id DESC LIMIT 2
"""


def run():
    db = sqlite3.connect(":memory:")
    try:
        db.executescript(Path(__file__).with_name("pages.sql").read_text())
        first = db.execute(PAGE, ("A",)).fetchall()
        db.execute("INSERT INTO holds VALUES ('A', 10, 10)")
        offset = db.execute(PAGE + " OFFSET 2", ("A",)).fetchall()
        cursor = db.execute(AFTER, ("A", *first[-1])).fetchall()
        assert first == [(10, 9), (10, 8)]
        assert offset == [(10, 8), (10, 7)]
        assert cursor == [(10, 7), (9, 6)]
        print("First page:", first)
        print("Offset after insert:", offset)
        print("Cursor after insert:", cursor)
    finally:
        db.close()


if __name__ == "__main__":
    run()
