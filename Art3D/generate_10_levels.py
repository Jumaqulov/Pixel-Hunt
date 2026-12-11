"""Generate BerryPicture.cs, BerryDeck.cs, and LevelCatalog.cs from Art3D/levels_10_data.json."""
from __future__ import annotations

import json
import random
from collections import deque
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DATA_PATH = ROOT / "Art3D" / "levels_10_data.json"
DATA_11_20_PATH = ROOT / "Art3D" / "levels_11_20_data.json"
BURROW = ROOT / "Unity3D" / "Assets" / "Burrow"

PALETTE = [
    ("K", "Cocoa", "#231F26"),
    ("R", "Cherry", "#F0323C"),
    ("P", "Pink", "#F55CA0"),
    ("F", "Blush", "#FF9EC4"),
    ("W", "White", "#FFFFFF"),
    ("Y", "Sunny", "#FFD928"),
    ("O", "Orange", "#FA8420"),
    ("N", "Umber", "#632B26"),
    ("C", "Cyan", "#2ED8CE"),
    ("S", "Sky", "#36B8FF"),
    ("B", "Royal", "#1970C6"),
    ("G", "Forest", "#198C32"),
    ("L", "Lime", "#6BE03B"),
    ("V", "Violet", "#AC8BF7"),
    ("I", "Cream", "#FFDAB8"),
    ("T", "Tan", "#D68945"),
]

VALID_SYMBOLS = {sym for sym, _, _ in PALETTE}

# Front to back, using the original fitted card IDs. Saves key pigment and
# capacity by Order, so change only the queues. Tests/BerryTray verifies the
# multi-slot routes, which can no longer be replayed in ascending ID order.
PUZZLE_QUEUES = {
    2: (
        (0, 1, 8),
        (11, 13, 9, 4, 5, 10),
        (6, 12, 3, 7, 2),
    ),
    # Six Lime crates clear the whole Lime region regardless of pickup order.
    # Sunny collects 10 of 12 and waits for Cherry behind it to expose two more.
    3: (
        (1, 8, 2, 3, 13, 30, 9, 6, 31, 11, 20, 18),
        (19, 16, 15, 29, 25, 5, 0, 7, 23),
        (28, 33, 26, 32, 17, 4, 10, 12, 14, 21, 22, 24, 27),
    ),
    4: (
        (27, 23, 14, 24),
        (20, 4, 28, 5),
        (25, 13, 2, 1, 12, 18),
        (0, 10, 19, 3, 6, 8, 11, 15, 16, 17, 21, 22),
        (29, 26, 30, 7, 9),
    ),
    5: (
        (8, 22, 15, 28),
        (30, 3, 18, 2),
        (24, 19, 12, 11, 1, 31, 21, 6, 23, 20),
        (26, 17, 7, 27, 5, 9),
        (14, 25, 10, 4, 29, 13, 16, 0),
    ),
    6: (
        (22, 19, 18, 24, 25),
        (16, 7, 2, 6, 29),
        (33, 21, 32, 10, 13),
        (0, 28, 12, 9, 1, 3, 4, 5, 8, 11, 14, 20, 27, 30),
        (31, 26, 15, 17, 23),
    ),
    7: (
        (27, 29, 25, 26, 4),
        (21, 24, 19, 32, 14),
        (20, 17, 22, 30, 23, 1, 2, 8, 11, 13),
        (16, 0, 3, 6, 7, 9, 10, 12, 15),
        (28, 31, 18, 33, 5),
    ),
    8: (
        (17, 22, 29, 7),
        (39, 32, 36, 27, 10, 21),
        (0, 33, 30, 37, 38, 2, 4, 9, 11, 13, 15, 20, 23, 25),
        (28, 19, 8, 16, 34, 3, 5, 14, 18, 26),
        (1, 35, 6, 31, 12, 24),
    ),
    9: (
        (17, 29, 27, 5),
        (23, 31, 34, 36, 35, 1, 20),
        (32, 25, 16, 8, 15, 24),
        (7, 30, 37, 19, 3),
        (0, 33, 22, 28, 2, 4, 6, 9, 10, 11, 12, 13, 14, 18, 21, 26),
    ),
    # Royal opens Cherry across lanes. Only Cherry 9 reveals Sunny 30,
    # which can use the last seat to open more Cherry beads.
    10: (
        (0, 4, 10, 18, 28, 32, 34, 25),
        (6, 24, 14, 36, 7, 13, 20, 29),
        (9, 30, 3, 1, 2, 5, 8, 11, 15),
        (33, 16, 17, 21, 23, 35, 37),
        (19, 12, 22, 27, 26, 31, 38),
    ),
    11: (
        (7, 19, 14, 21, 44, 25, 33, 34, 36, 23, 39, 37),
        (16, 0, 11, 29, 27, 26, 1, 32, 35, 38, 40, 43),
        (4, 24, 54, 13, 17, 18, 22, 46, 49, 51, 53, 48),
        (52, 6, 9, 15, 28, 42, 47, 57, 55, 56, 50),
        (2, 8, 10, 3, 30, 20, 5, 12, 31, 41, 45),
    ),
    12: (
        (57, 55, 42, 24, 53, 63, 62, 61, 60, 58, 54, 51, 50),
        (56, 0, 4, 8, 12, 16, 20, 25, 29, 34, 38, 43, 47),
        (59, 1, 5, 9, 13, 17, 21, 26, 30, 35, 39, 44, 48),
        (52, 2, 6, 10, 14, 18, 31, 27, 22, 36, 40, 45, 49),
        (32, 3, 7, 11, 15, 19, 23, 28, 33, 37, 41, 46),
    ),
    13: (
        (3, 4, 8, 12, 16, 18, 33, 27, 37, 47, 49, 51, 52),
        (17, 11, 28, 20, 22, 34, 25, 32, 24, 44, 38, 42, 35),
        (57, 5, 10, 53, 21, 23, 31, 50, 14, 55, 60, 62, 63),
        (39, 0, 6, 7, 13, 29, 19, 15, 30, 36, 40, 54, 56),
        (58, 1, 26, 9, 2, 41, 43, 45, 46, 48, 59, 61, 64),
    ),
    14: (
        (0, 2, 3, 14, 4, 19, 24, 33, 43, 50, 59, 60, 63, 66, 67),
        (36, 28, 47, 18, 16, 26, 12, 62, 53, 69, 64, 21, 61, 70, 71),
        (1, 22, 13, 6, 9, 10, 11, 5, 29, 23, 32, 39, 48, 57),
        (25, 40, 17, 15, 55, 7, 31, 20, 41, 44, 45, 54, 38, 51),
        (56, 8, 27, 30, 34, 42, 37, 52, 46, 49, 35, 58, 65, 68),
    ),
    15: (
        (31, 56, 36, 59, 30, 65, 71, 70, 68, 67, 66, 64, 62, 61, 60),
        (43, 0, 4, 8, 12, 16, 20, 24, 29, 35, 40, 45, 49, 53, 58),
        (63, 1, 5, 9, 13, 17, 21, 25, 32, 37, 41, 46, 50, 54),
        (69, 2, 6, 10, 14, 18, 22, 38, 33, 26, 42, 47, 51, 55),
        (28, 3, 7, 11, 23, 19, 15, 27, 34, 39, 44, 48, 52, 57),
    ),
    16: (
        (2, 10, 15, 16, 17, 29, 32, 35, 59, 43, 62, 45, 52, 41, 60, 44, 63),
        (54, 1, 25, 4, 6, 7, 8, 19, 28, 37, 83, 70, 73, 75, 67, 81, 77),
        (3, 57, 11, 12, 13, 20, 22, 33, 38, 40, 46, 47, 65, 61, 53, 66, 72),
        (14, 68, 23, 24, 27, 71, 39, 50, 64, 69, 31, 74, 78, 82, 79, 80, 76),
        (26, 5, 36, 0, 9, 18, 30, 34, 21, 42, 48, 49, 51, 55, 56, 58),
    ),
    17: (
        (1, 30, 25, 14, 22, 23, 8, 26, 29, 33, 36, 53, 71, 63, 68, 56),
        (69, 19, 9, 11, 0, 31, 32, 37, 46, 50, 70, 64, 55, 73, 76, 77),
        (45, 5, 6, 7, 15, 16, 18, 42, 39, 40, 24, 43, 54, 51, 58, 60),
        (13, 67, 28, 34, 35, 44, 47, 49, 57, 59, 61, 74, 72, 65, 75),
        (27, 10, 20, 4, 2, 12, 21, 3, 17, 38, 41, 48, 52, 62, 66),
    ),
    18: (
        (0, 2, 6, 13, 23, 29, 30, 31, 41, 42, 43, 44, 45, 51, 57, 63, 70, 69),
        (1, 48, 28, 8, 5, 19, 21, 25, 32, 17, 54, 33, 37, 53, 71, 59, 66, 34),
        (61, 11, 14, 16, 20, 26, 35, 38, 39, 52, 62, 64, 67, 73, 74, 76, 82),
        (3, 58, 4, 47, 10, 27, 22, 56, 9, 50, 55, 49, 60, 65, 68, 75, 77),
        (7, 81, 12, 15, 24, 18, 36, 40, 79, 78, 72, 46, 84, 83, 80, 86, 85),
    ),
    19: (
        (0, 4, 15, 17, 19, 20, 32, 34, 49, 51, 53, 60, 63, 64, 71, 74, 75, 78),
        (6, 58, 10, 12, 39, 24, 28, 38, 22, 56, 59, 68, 70, 80, 81, 82, 83, 86),
        (1, 37, 3, 8, 13, 14, 21, 29, 61, 44, 33, 48, 52, 54, 55, 46, 65),
        (2, 42, 16, 23, 25, 27, 30, 36, 35, 31, 9, 43, 50, 62, 73, 77, 79),
        (11, 69, 7, 5, 18, 26, 40, 41, 45, 47, 57, 66, 67, 72, 76, 84, 85),
    ),
    20: (
        (2, 6, 14, 18, 23, 35, 31, 58, 55, 56, 51, 65, 72, 73, 74, 85, 83, 84, 76),
        (77, 10, 43, 25, 27, 30, 16, 46, 48, 50, 53, 63, 82, 86, 87, 88, 89, 90, 91),
        (5, 38, 7, 11, 15, 19, 26, 29, 32, 36, 40, 44, 52, 62, 81, 71, 78, 64),
        (61, 3, 9, 12, 13, 17, 20, 24, 47, 37, 42, 59, 34, 45, 67, 75, 79, 80),
        (0, 1, 4, 8, 41, 22, 28, 33, 39, 21, 49, 54, 57, 60, 66, 70, 69, 68),
    ),
}


def build_deck(level: dict) -> tuple[int, int, list[tuple[int, str, int, int]]]:
    rows = level["rows"]
    h = len(rows)
    w = len(rows[0])
    seats = 5
    columns = 3 if level["id"] <= 3 else 5

    board = [[None if ch == "." else ch for ch in row] for row in rows]
    active_total = sum(1 for row in board for ch in row if ch is not None)
    rng = random.Random(9100 + level["id"])

    def edges() -> dict[str, list[tuple[int, int]]]:
        q = deque([(h, w // 2)])
        seen = set(q)
        res: dict[str, list[tuple[int, int]]] = {}
        while q:
            r, c = q.popleft()
            for dr, dc in ((1, 0), (0, -1), (0, 1), (-1, 0)):
                p = (r + dr, c + dc)
                y, x = p
                if p in seen or not (-1 <= y <= h and -1 <= x <= w):
                    continue
                seen.add(p)
                ch = board[y][x] if 0 <= y < h and 0 <= x < w else None
                if ch is None:
                    q.append(p)
                else:
                    res.setdefault(ch, []).append(p)
        return res

    order: list[tuple[str, int]] = []
    last: dict[str, int] = {}
    removed = 0
    while removed < active_total:
        k = len(order)
        exposed = edges()
        assert exposed, f"Stalled at {removed}/{active_total} on level {level['id']}"
        ch = max(
            exposed,
            key=lambda c: min(len(exposed[c]), 32) + min(k - last.get(c, -8), 12) * 2 + rng.random() * 5,
        )
        want = rng.randint(20, 35) if level["id"] <= 10 else rng.randint(31, 38)
        n = 0
        while n < want and ch in exposed:
            y, x = exposed[ch][0]
            board[y][x] = None
            n += 1
            exposed = edges()
        order.append((ch, n))
        last[ch] = k
        removed += n

    # Check every box size fits in 1..39 and totals match active_total
    assert removed == active_total
    assert all(1 <= n <= 39 for _, n in order)

    queues = PUZZLE_QUEUES.get(level["id"])
    if queues is not None:
        assert len(queues) == columns
        assert sorted(i for queue in queues for i in queue) == list(range(len(order)))
        deal = [(lane, *order[i], i) for lane, queue in enumerate(queues) for i in queue]
        return seats, columns, deal

    # Compute symbols reachable from outside at board start (0 pixels delivered).
    def open_at_start(src_rows: list[str]) -> set[str]:
        q = deque([(h, w // 2)])
        seen = set(q)
        res: set[str] = set()
        while q:
            r, c = q.popleft()
            for dr, dc in ((1, 0), (0, -1), (0, 1), (-1, 0)):
                p = (r + dr, c + dc)
                y, x = p
                if p in seen or not (-1 <= y <= h and -1 <= x <= w):
                    continue
                seen.add(p)
                ch = src_rows[y][x] if 0 <= y < h and 0 <= x < w else "."
                if ch == ".":
                    q.append(p)
                else:
                    res.add(ch)
        return res

    initial_open = open_at_start(rows)
    buried = [i for i, (sym, _) in enumerate(order) if sym not in initial_open]
    cols = [[] for _ in range(columns)]
    if len(buried) >= seats:
        trap_col = columns - 1
        trap_indices = buried[-seats:]
        trap_set = set(trap_indices)
        # Put 5 genuinely buried cards at the front of the rightmost lane, then any trailing cards >= trap_indices[-1].
        for i in trap_indices:
            sym, n = order[i]
            cols[trap_col].append((trap_col, sym, n, i))
        other_cols = list(range(columns - 1))
        other_pos = 0
        for i, (sym, n) in enumerate(order):
            if i in trap_set:
                continue
            if i == 0:
                col = 0
            else:
                col = other_cols[other_pos % len(other_cols)]
                other_pos += 1
            cols[col].append((col, sym, n, i))
    else:
        for start in range(0, len(order), columns):
            lanes = list(range(columns))
            if start:
                rng.shuffle(lanes)
            for off, (col, (sym, n)) in enumerate(zip(lanes, order[start : start + columns])):
                cols[col].append((col, sym, n, start + off))

    deal = [card for col_cards in cols for card in col_cards]

    # The remaining levels retain their ascending, single-slot solution.
    sim_board = [[None if ch == "." else ch for ch in row] for row in rows]
    sim_cols = [list(c) for c in cols]

    def sim_edges() -> dict[str, list[tuple[int, int]]]:
        q = deque([(h, w // 2)])
        seen = set(q)
        res: dict[str, list[tuple[int, int]]] = {}
        while q:
            r, c = q.popleft()
            for dr, dc in ((1, 0), (0, -1), (0, 1), (-1, 0)):
                p = (r + dr, c + dc)
                y, x = p
                if p in seen or not (-1 <= y <= h and -1 <= x <= w):
                    continue
                seen.add(p)
                ch = sim_board[y][x] if 0 <= y < h and 0 <= x < w else None
                if ch is None:
                    q.append(p)
                else:
                    res.setdefault(ch, []).append(p)
        return res

    # Simulate exact Order 0..N-1 in front-only mode
    expected = 0
    sim_removed = 0
    while expected < len(order):
        found_col = None
        for ci, col_cards in enumerate(sim_cols):
            if col_cards and col_cards[0][3] == expected:
                found_col = ci
                break
        assert found_col is not None, f"Level {level['id']}: order {expected} is buried behind another card!"
        _, sym, size, _ = sim_cols[found_col].pop(0)
        for _ in range(size):
            ex = sim_edges()
            assert sym in ex, f"Level {level['id']}: {sym} not reachable at order {expected}"
            y, x = ex[sym][0]
            sim_board[y][x] = None
            sim_removed += 1
        expected += 1
    assert sim_removed == active_total
    return seats, columns, deal


def q(s: str) -> str:
    return f'"{s}"'


def main() -> None:
    data = json.loads(DATA_PATH.read_text(encoding="utf-8"))
    levels = list(data["levels"])
    if DATA_11_20_PATH.exists():
        levels.extend(json.loads(DATA_11_20_PATH.read_text(encoding="utf-8"))["levels"])
    assert len(levels) == 20, f"Expected 20 levels, got {len(levels)}"

    # Verify all row symbols exist in PALETTE
    for lvl in levels:
        for row in lvl["rows"]:
            for ch in row:
                assert ch == "." or ch in VALID_SYMBOLS, f"Unknown symbol {ch!r} in level {lvl['id']}"

    # 1. Generate BerryPicture.cs
    symbols = "".join(sym for sym, _, _ in PALETTE)
    names = [name for _, name, _ in PALETTE]
    hexes = [hx for _, _, hx in PALETTE]
    bp = "// Generated by Art3D/generate_10_levels.py.\nnamespace MosaicBurrow\n{\n    internal static class BerryPicture\n    {\n"
    bp += f"        internal const string Symbols = {q(symbols)};\n"
    bp += "        internal static readonly string[] Names =\n        {\n            " + ",\n            ".join(map(q, names)) + "\n        };\n"
    bp += "        internal static readonly string[] Hex =\n        {\n            " + ",\n            ".join(map(q, hexes)) + "\n        };\n"
    bp += "    }\n}\n"
    (BURROW / "BerryPicture.cs").write_text(bp, encoding="utf-8")

    # 2. Generate BerryDeck.cs and LevelCatalog.cs
    deck_lines = [
        "// Generated by Art3D/generate_10_levels.py. Order is a stable card ID used by saved games.",
        "namespace MosaicBurrow",
        "{",
        "    internal static class BerryDeck",
        "    {",
    ]
    cat_entries = []

    for lvl in levels:
        seats, columns, deal = build_deck(lvl)
        idx_tag = f"{lvl['id']:02d}"
        rows = lvl["rows"]
        active = sum(1 for row in rows for ch in row if ch != ".")

        deck_lines.append(f"        internal static readonly string[] Rows{idx_tag} =")
        deck_lines.append("        {")
        for r_i, row in enumerate(rows):
            comma = "," if r_i < len(rows) - 1 else ""
            deck_lines.append(f'            "{row}"{comma}')
        deck_lines.append("        };")
        deck_lines.append(f"        internal static readonly (int Lane, char Symbol, int Size, int Order)[] Deal{idx_tag} =")
        deck_lines.append("        {")
        for c_i, (lane, sym, size, ord_i) in enumerate(deal):
            comma = "," if c_i < len(deal) - 1 else ""
            deck_lines.append(f"            ({lane}, '{sym}', {size}, {ord_i}){comma}")
        deck_lines.append("        };")

        cat_entries.append(
            f'            new LevelInfo("{lvl["name"]}", BerryDeck.Rows{idx_tag}, {seats}, {columns}, BerryDeck.Deal{idx_tag}),'
        )
        print(
            f"Level {idx_tag} {lvl['name']:<18} {len(rows[0])}x{len(rows)} "
            f"active={active:4d} seats={seats} cols={columns} boxes={len(deal):2d} first={deal[0]}"
        )

    deck_lines.append("    }")
    deck_lines.append("}")
    (BURROW / "BerryDeck.cs").write_text("\n".join(deck_lines) + "\n", encoding="utf-8")

    cat = """// Generated by Art3D/generate_10_levels.py.
namespace MosaicBurrow
{
    internal sealed class LevelInfo
    {
        internal readonly string Name;
        internal readonly string[] Rows;
        internal readonly int Seats, Columns, ActiveCount;
        internal readonly bool FrontOnly;
        internal readonly (int Lane, char Symbol, int Size, int Order)[] Deal;

        internal LevelInfo(string name, string[] rows, int seats, int columns,
            (int Lane, char Symbol, int Size, int Order)[] deal, bool frontOnly = true)
        {
            Name = name;
            Rows = rows;
            Seats = seats;
            Columns = columns;
            Deal = deal;
            FrontOnly = frontOnly;
            int active = 0;
            foreach (string row in rows)
                foreach (char ch in row)
                    if (ch != '.') active++;
            ActiveCount = active;
        }
    }

    internal static class LevelCatalog
    {
        // A picture uses the same 16-color palette and row order as its playable 3D beads.
        internal static readonly LevelInfo[] All =
        {
""" + "\n".join(cat_entries) + """
        };
    }
}
"""
    (BURROW / "LevelCatalog.cs").write_text(cat, encoding="utf-8")


if __name__ == "__main__":
    main()
