"""Generates Assets/Game/Levels/level01.txt — "Sunny Meadow", the tutorial level.

The terrain is a height profile (rolling hills, valleys, plateaus, slopes, pits); spawns are
placed on top of it. The generated .txt is the real level file and is safe to edit by hand.

Legend (one char = one 1x1 cell, bottom line = y 0):
  # ground   = one-way platform   ^ spikes   H ladder
  /  \\  45-degree slope up / down      { }  gentle rise (low half, high half)   [ ]  gentle fall (high, low)
  P player   G gem   C cherry   S star   F fire power-up   B crate
  K checkpoint   E goal
  o opossum  e eagle  f frog  p piranha plant
  decor: t tree  n pine  b bush  r rock  m shrooms  h house
Run:  python tools/levels/level01.py
"""
from pathlib import Path

H = 22
heights = []   # ground height per column (cells 0..h-1 are ground)
tops = {}      # x -> slope char sitting on top of the column
cur = 5


def flat(n):
    for _ in range(n):
        heights.append(cur)


def steep_up(n):
    global cur
    for _ in range(n):
        tops[len(heights)] = "/"
        heights.append(cur)
        cur += 1


def steep_down(n):
    global cur
    for _ in range(n):
        cur -= 1
        tops[len(heights)] = "\\"
        heights.append(cur)


def gentle_up(n):
    global cur
    for _ in range(n):
        tops[len(heights)] = "{"
        heights.append(cur)
        tops[len(heights)] = "}"
        heights.append(cur)
        cur += 1


def gentle_down(n):
    global cur
    for _ in range(n):
        cur -= 1
        tops[len(heights)] = "["
        heights.append(cur)
        tops[len(heights)] = "]"
        heights.append(cur)


def pit(n):
    for _ in range(n):
        heights.append(0)


def block(n, h):
    """A raised block of height h (then return to the current height)."""
    for _ in range(n):
        heights.append(h)


def X():
    return len(heights)


# ------------------------------------------------------------------ terrain profile
marks = {}
marks["start"] = X(); flat(15)                       # 0  start meadow
marks["hill1"] = X(); gentle_up(2); flat(6)          # 15 first gentle hill
marks["hill1_down"] = X(); steep_down(2); flat(4)    # 29 steep descent
marks["pit1"] = X(); pit(3)                          # 35 first pit
marks["stairs"] = X(); flat(12)                      # 38 platform stairs + opossum
marks["hill2"] = X(); gentle_up(3); flat(6)          # 50 big hill with a crate
marks["hill2_down"] = X(); steep_down(3); flat(6)    # 62 descent, checkpoint
marks["mountain"] = X(); MOUNTAIN_W = 46; flat(MOUNTAIN_W)  # painted below: cave inside, summit route on top
flat(3)
marks["dash_gap"] = X(); pit(7)                      # 71 dash gap
marks["valley_in"] = X(); flat(5); steep_down(2)     # 78 into the valley
marks["valley"] = X(); flat(10)                      # 85 valley floor (frog, eagle)
marks["valley_out"] = X(); steep_up(2); flat(10)     # 95 out of the valley, ladder
marks["ridge"] = X(); gentle_up(2); flat(10)         # 107 ridge with spikes
marks["ridge_down"] = X(); steep_down(2); flat(8)    # 121
marks["tower"] = X(); block(2, 7); block(5, 10)      # 131 tall block, secret route
marks["after_tower"] = X(); flat(14)                 # 138 fire + piranha
marks["rolling"] = X()                               # 152 rolling hills
gentle_up(1); flat(2); gentle_down(1); flat(2); gentle_up(2); flat(3); steep_down(2); flat(3)
marks["pit2"] = X(); pit(3)
marks["final"] = X(); flat(12); gentle_up(1); flat(4); steep_up(1); flat(14)
W = X()

# ------------------------------------------------------------------ grid
grid = [["."] * W for _ in range(H)]


def set_cell(x, y, ch):
    if 0 <= x < W and 0 <= y < H:
        grid[H - 1 - y][x] = ch


def get_cell(x, y):
    return grid[H - 1 - y][x] if 0 <= x < W and 0 <= y < H else "#"


for x, h in enumerate(heights):
    for y in range(h):
        set_cell(x, y, "#")
    if x in tops:
        set_cell(x, h, tops[x])


# ------------------------------------------------------------------ the mountain (cave + summit)
mx = marks["mountain"]
cave_floor = {}  # x -> first free cell above the cave floor


def mountain_top(i):
    if i < 2: return 5
    if i <= 3: return {2: 12, 3: 14}[i]
    if 16 <= i <= 20: return 17
    if 37 <= i <= 40: return 15 - (i - 37)
    if 41 <= i <= 43: return 12
    if i >= 44: return 5
    return 16


def cave_span(i):
    """(floor, ceiling) of the cave in column i, or None. Cave cells are floor..ceiling-1."""
    if i < 2 or i > 45: return None
    if i <= 9: return 5, 10
    if i == 10: return 4, 10
    if i == 11: return 3, 11
    if i <= 21: return 3, 11
    if i == 22: return 3, 11
    if i == 23: return 4, 10
    if 27 <= i <= 28: return 5, 14   # secret shaft up to star #2
    if i <= 31: return 5, 9          # low tunnel
    return 5, 10


floor_slopes = {10: "\\", 11: "\\", 22: "/", 23: "/"}
top_slopes = {14: "{", 15: "}", 21: "[", 22: "]", 37: "\\", 38: "\\", 39: "\\", 40: "\\"}
for i in range(MOUNTAIN_W):
    x = mx + i
    top = mountain_top(i)
    for y in range(H):
        set_cell(x, y, "#" if y < top else ".")
    if i in top_slopes:
        set_cell(x, top, top_slopes[i])
    heights[x] = top
    if i in top_slopes: tops[x] = top_slopes[i]
    elif x in tops: del tops[x]
    span = cave_span(i)
    if span:
        f, c = span
        for y in range(f, c):
            set_cell(x, y, "~")
        if i in floor_slopes:
            set_cell(x, f, floor_slopes[i])
            cave_floor[x] = f + 1
        else:
            cave_floor[x] = f


def surface(x):
    """y of the first free cell above the ground at column x (above a slope cell)."""
    return heights[x] + (1 if x in tops else 0)


def put(x, ch, lift=0):
    set_cell(x, surface(x) + lift, ch)


def at(x, y, ch):
    set_cell(x, y, ch)


def gem(x, y):
    if get_cell(x, y) in ".~":
        set_cell(x, y, "G")


def gems_surface(x0, x1, lift=0, step=1):
    for x in range(x0, x1 + 1, step):
        if heights[x] > 0:
            gem(x, surface(x) + lift)


def arc(x0, x1, base_y, height):
    n = x1 - x0
    for i, x in enumerate(range(x0, x1 + 1)):
        t = i / n if n else 0.5
        gem(x, base_y + round(height * (1 - (2 * t - 1) ** 2)))


def plat(x0, x1, y):
    for x in range(x0, x1 + 1):
        at(x, y, "=")


m = marks
# 1. Start meadow
put(m["start"] + 1, "h")
put(m["start"] + 3, "P")
put(m["start"] + 8, "b")
gems_surface(m["start"] + 6, m["start"] + 14)
put(m["start"] + 11, "m")
put(m["start"] + 13, "u")                 # a bunny to greet the player

# 2. First gentle hill: gems ride the slope, a tree on top
gems_surface(m["hill1"], m["hill1"] + 9)
put(m["hill1"] + 7, "t")
at(m["hill1"] + 6, surface(m["hill1"] + 6) + 3, "q")

# 3. Steep descent, then the first pit with a gem arc
gems_surface(m["hill1_down"], m["hill1_down"] + 5)
arc(m["pit1"] - 1, m["pit1"] + 3, surface(m["pit1"] - 1) + 1, 3)

# 4. One-way stairs to star #1, opossum on the flat
s = m["stairs"]
plat(s + 1, s + 4, 8)
plat(s + 5, s + 8, 11)
plat(s + 9, s + 12, 14)
for x0, y in ((s + 2, 9), (s + 6, 12), (s + 10, 15)):
    for x in range(x0, x0 + 2):
        gem(x, y)
at(s + 11, 17, "S")
put(s + 7, "o")
gems_surface(s, s + 11)
put(s + 1, "r")

# 5. Big hill with a crate on top
gems_surface(m["hill2"], m["hill2"] + 5, 1)
put(m["hill2"] + 8, "B")
gems_surface(m["hill2"] + 9, m["hill2"] + 11)
put(m["hill2"] + 7, "n")

# 6. Steep descent to a checkpoint
gems_surface(m["hill2_down"], m["hill2_down"] + 2, 1)
put(m["hill2_down"] + 6, "K")

# 6b. The mountain. Outside: a one-way ledge up to the roof. Summit: bees, a squirrel, gems.
plat(mx - 4, mx - 1, 8)
for x in range(mx - 4, mx): gem(x, 9)
gems_surface(mx + 4, mx + 36, 0, 2)
at(mx + 10, 19, "q")
at(mx + 30, 19, "q")
put(mx + 25, "w")
put(mx + 8, "t")

# Inside the cave
def cave_put(i, ch, lift=0):
    at(mx + i, cave_floor[mx + i] + lift, ch)

def cave_gems(i0, i1, lift=0, step=1):
    for i in range(i0, i1 + 1, step):
        gem(mx + i, cave_floor[mx + i] + lift)

cave_gems(3, 9)
at(mx + 6, 7, "T")
cave_gems(12, 21, 1, 1)
at(mx + 13, 6, "T")
at(mx + 15, 3, "R")                    # ancient doorway, 2x3
at(mx + 20, 6, "T")
for i in (13, 21):
    at(mx + i, 10, "v")                # bats hang under the ceiling
cave_put(18, "B")
cave_put(17, "C", 2)
cave_gems(24, 26)
cave_put(25, "a")
plat(mx + 27, mx + 28, 8)              # the secret shaft
plat(mx + 27, mx + 28, 11)
at(mx + 27, 13, "S")
gem(mx + 28, 13)
cave_gems(29, 31)
cave_gems(33, 43, 0, 2)
cave_put(38, "a")
at(mx + 35, 9, "v")
at(mx + 41, 7, "T")

# 7. Dash gap with a gem line (star #2 now lives in the cave shaft)
g = m["dash_gap"]
for x in range(g, g + 7):
    gem(x, surface(g - 1) + 2)
at(g + 3, surface(g - 1) + 5, "G")

# 8. Valley: a frog on the floor, an eagle above
gems_surface(m["valley_in"], m["valley_in"] + 6)
v = m["valley"]
gems_surface(v, v + 9)
put(v + 6, "f")
at(v + 3, surface(v) + 6, "e")
put(v + 1, "b")
put(m["valley_in"] + 2, "g")

# 9. Out of the valley: a ladder to a cherry ledge
o = m["valley_out"]
gems_surface(o, o + 4)
lx = o + 6
for y in range(surface(lx), 11):
    at(lx, y, "H")
plat(lx - 2, lx + 6, 11)
at(lx + 2, 12, "C")
for x in range(lx + 3, lx + 6):
    gem(x, 12)
put(o + 10, "t")

# 10. Ridge with spikes and a safe platform above them
r = m["ridge"]
gems_surface(r, r + 3, 1)
for x in range(r + 7, r + 11):
    put(x, "^")
plat(r + 6, r + 11, surface(r + 7) + 4)
for x in range(r + 7, r + 11):
    gem(x, surface(r + 7) + 5)
put(r + 13, "m")
put(r + 4, "l")

# 11. Down from the ridge, a frog
d = m["ridge_down"]
gems_surface(d, d + 9)
put(d + 7, "f")

# 12. The tower and the secret route to star #3
t = m["tower"]
gems_surface(t + 2, t + 6, 1)
plat(t + 9, t + 12, 13)
plat(t + 14, t + 16, 16)
at(t + 15, 18, "S")
for x in range(t + 9, t + 12):
    gem(x, 14)

# 13. Fire power-up, then a piranha plant to roast
a = m["after_tower"]
put(a + 4, "F")
put(a + 1, "x")                            # spiky beetle: dash or burn it, no stomping
gems_surface(a + 2, a + 7)
put(a + 10, "p")
put(a + 13, "r")

# 14. Rolling hills, gems follow every bump
rr = m["rolling"]
gems_surface(rr, m["pit2"] - 1, 1)
at(rr + 9, surface(rr + 9) + 4, "q")

# 15. Last pit, checkpoint, final stretch to the goal
p2 = m["pit2"]
arc(p2 - 1, p2 + 3, surface(p2 - 1) + 1, 2)
f = m["final"]
put(f + 2, "K")
put(f + 8, "o")
put(f + 18, "a")
put(f + 22, "w")
put(f + 27, "u")
gems_surface(f + 4, f + 30)
at(f + 14, surface(f + 14) + 5, "e")
plat(f + 12, f + 16, surface(f + 12) + 4)
for x in range(f + 12, f + 17):
    gem(x, surface(f + 12) + 5)
put(f + 24, "t")
put(f + 20, "b")
put(W - 5, "E")  # the goal is a house

out = Path(__file__).resolve().parents[2] / "Assets" / "Game" / "Levels" / "level01.txt"
out.parent.mkdir(parents=True, exist_ok=True)
text = "\n".join("".join(r) for r in grid) + "\n"
out.write_text("; Level 01 - Sunny Meadow (generated by tools/levels/level01.py, safe to edit by hand)\n" + text, encoding="utf-8")
counts = {c: text.count(c) for c in "GSCKBFofepEvaqlxguwTR~"}
print(out.name, W, "x", H, counts)
