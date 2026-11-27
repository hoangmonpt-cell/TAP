import os
import math
from PIL import Image, ImageDraw

out_dir = r'Assets/UI/Textures/Generated'
os.makedirs(out_dir, exist_ok=True)

SILHOUETTE_COLOR = (220, 235, 240, 225)
ACCENT_COLOR = (0, 227, 184, 255)
GOLD_COLOR = (248, 211, 72, 255)

def draw_classic(draw, w, h):
    # Compact semi-auto pistol
    # Slide
    draw.polygon([(70, 35), (230, 35), (230, 58), (70, 58)], fill=SILHOUETTE_COLOR)
    # Barrel tip
    draw.rectangle([(230, 42), (242, 54)], fill=SILHOUETTE_COLOR)
    # Grip
    draw.polygon([(100, 58), (145, 58), (125, 105), (85, 102)], fill=SILHOUETTE_COLOR)
    # Trigger guard
    draw.polygon([(145, 58), (170, 58), (160, 78), (140, 75)], outline=SILHOUETTE_COLOR, width=3)
    # Trigger
    draw.line([(150, 60), (145, 70)], fill=SILHOUETTE_COLOR, width=3)

def draw_shorty(draw, w, h):
    # Sawed-off sidearm shotgun
    draw.rectangle([(50, 42), (260, 54)], fill=SILHOUETTE_COLOR)
    draw.rectangle([(50, 54), (260, 62)], fill=SILHOUETTE_COLOR)
    # Break action receiver
    draw.polygon([(80, 40), (140, 40), (135, 68), (80, 65)], fill=SILHOUETTE_COLOR)
    # Curved sawed off grip
    draw.polygon([(90, 65), (120, 68), (95, 102), (70, 95)], fill=SILHOUETTE_COLOR)

def draw_frenzy(draw, w, h):
    # Machine pistol with forward magazine
    # Upper receiver
    draw.polygon([(80, 28), (225, 28), (225, 58), (75, 58)], fill=SILHOUETTE_COLOR)
    # Muzzle comp
    draw.rectangle([(225, 34), (238, 52)], fill=SILHOUETTE_COLOR)
    # Pistol grip rear
    draw.polygon([(85, 58), (120, 58), (105, 108), (75, 105)], fill=SILHOUETTE_COLOR)
    # Forward magwell / grip angled forward
    draw.polygon([(150, 58), (180, 58), (195, 108), (170, 108)], fill=SILHOUETTE_COLOR)
    # Trigger guard connecting grips
    draw.rectangle([(120, 62), (150, 68)], fill=SILHOUETTE_COLOR)

def draw_ghost(draw, w, h):
    # Sleek silenced pistol
    draw.polygon([(65, 38), (185, 38), (185, 58), (65, 58)], fill=SILHOUETTE_COLOR)
    # Integrated Silencer cylinder
    draw.rectangle([(185, 34), (265, 62)], fill=SILHOUETTE_COLOR)
    # Grip
    draw.polygon([(85, 58), (125, 58), (105, 106), (70, 102)], fill=SILHOUETTE_COLOR)
    # Trigger guard
    draw.polygon([(125, 58), (148, 58), (140, 76), (120, 74)], outline=SILHOUETTE_COLOR, width=3)

def draw_sheriff(draw, w, h):
    # Heavy magnum revolver
    # Heavy long hexagonal barrel
    draw.polygon([(135, 36), (255, 36), (255, 58), (135, 58)], fill=SILHOUETTE_COLOR)
    # Cylinder
    draw.rectangle([(105, 42), (135, 66)], fill=SILHOUETTE_COLOR)
    # Frame & hammer
    draw.polygon([(75, 36), (105, 36), (105, 66), (75, 58)], fill=SILHOUETTE_COLOR)
    # Western style curved grip
    draw.polygon([(80, 58), (115, 66), (100, 110), (65, 102)], fill=SILHOUETTE_COLOR)

def draw_stinger(draw, w, h):
    # Compact high firerate SMG
    draw.rectangle([(80, 32), (235, 56)], fill=SILHOUETTE_COLOR)
    # Barrel tip
    draw.rectangle([(235, 40), (250, 48)], fill=SILHOUETTE_COLOR)
    # Top rail
    draw.rectangle([(100, 26), (210, 32)], fill=SILHOUETTE_COLOR)
    # Grip
    draw.polygon([(100, 56), (130, 56), (115, 98), (90, 96)], fill=SILHOUETTE_COLOR)
    # Straight magazine
    draw.polygon([(145, 56), (165, 56), (155, 105), (140, 105)], fill=SILHOUETTE_COLOR)
    # Collapsed wire stock
    draw.rectangle([(40, 40), (80, 46)], fill=SILHOUETTE_COLOR)
    draw.polygon([(40, 35), (46, 35), (46, 75), (40, 75)], fill=SILHOUETTE_COLOR)

def draw_spectre(draw, w, h):
    # Silenced SMG
    draw.rectangle([(75, 32), (185, 58)], fill=SILHOUETTE_COLOR)
    # Long suppressor
    draw.rectangle([(185, 36), (265, 54)], fill=SILHOUETTE_COLOR)
    # Top tactical rail & sight
    draw.polygon([(95, 24), (165, 24), (160, 32), (100, 32)], fill=SILHOUETTE_COLOR)
    # Pistol grip
    draw.polygon([(95, 58), (128, 58), (112, 102), (85, 98)], fill=SILHOUETTE_COLOR)
    # Curved banana mag
    draw.polygon([(145, 58), (170, 58), (158, 108), (135, 106)], fill=SILHOUETTE_COLOR)
    # Minimal stock
    draw.polygon([(35, 38), (75, 38), (75, 50), (45, 68), (35, 68)], fill=SILHOUETTE_COLOR)

def draw_bucky(draw, w, h):
    # Pump action shotgun
    draw.rectangle([(55, 38), (265, 50)], fill=SILHOUETTE_COLOR)
    # Magazine tube under barrel
    draw.rectangle([(120, 50), (245, 58)], fill=SILHOUETTE_COLOR)
    # Ribbed pump grip
    draw.rectangle([(155, 48), (205, 62)], fill=SILHOUETTE_COLOR)
    # Receiver
    draw.rectangle([(85, 38), (135, 60)], fill=SILHOUETTE_COLOR)
    # Solid wooden/polymer stock
    draw.polygon([(25, 44), (85, 38), (85, 64), (55, 78), (25, 75)], fill=SILHOUETTE_COLOR)

def draw_judge(draw, w, h):
    # Drum magazine automatic combat shotgun
    draw.rectangle([(65, 30), (250, 52)], fill=SILHOUETTE_COLOR)
    # Carry handle / raised rail
    draw.polygon([(85, 20), (185, 20), (175, 30), (95, 30)], fill=SILHOUETTE_COLOR)
    # Huge drum mag
    draw.ellipse([(125, 48), (175, 98)], fill=SILHOUETTE_COLOR)
    # Pistol grip
    draw.polygon([(85, 52), (115, 52), (100, 96), (75, 94)], fill=SILHOUETTE_COLOR)
    # Fixed tactical stock
    draw.polygon([(30, 32), (65, 32), (65, 60), (45, 76), (30, 72)], fill=SILHOUETTE_COLOR)

def draw_bulldog(draw, w, h):
    # Bullpup assault rifle
    draw.rectangle([(70, 32), (255, 52)], fill=SILHOUETTE_COLOR)
    # Forward barrel
    draw.rectangle([(255, 38), (275, 46)], fill=SILHOUETTE_COLOR)
    # Top carry rail with optic
    draw.polygon([(90, 20), (190, 20), (200, 32), (80, 32)], fill=SILHOUETTE_COLOR)
    # Forward pistol grip
    draw.polygon([(145, 52), (175, 52), (160, 96), (135, 94)], fill=SILHOUETTE_COLOR)
    # Bullpup rear magazine behind grip
    draw.polygon([(80, 52), (105, 52), (95, 102), (75, 100)], fill=SILHOUETTE_COLOR)
    # Rear buttpad
    draw.polygon([(45, 32), (70, 32), (70, 75), (45, 70)], fill=SILHOUETTE_COLOR)

def draw_guardian(draw, w, h):
    # Semi-auto precision battle rifle
    draw.rectangle([(65, 34), (255, 48)], fill=SILHOUETTE_COLOR)
    # Long match barrel & muzzle brake
    draw.rectangle([(255, 38), (285, 44)], fill=SILHOUETTE_COLOR)
    # DMR Optic scope
    draw.polygon([(105, 18), (175, 18), (165, 34), (115, 34)], fill=SILHOUETTE_COLOR)
    # Grip
    draw.polygon([(100, 48), (130, 48), (115, 92), (90, 90)], fill=SILHOUETTE_COLOR)
    # Straight box magazine
    draw.polygon([(145, 48), (170, 48), (162, 85), (140, 85)], fill=SILHOUETTE_COLOR)
    # Precision stock with cheek rest
    draw.polygon([(25, 32), (65, 34), (65, 65), (45, 76), (25, 72)], fill=SILHOUETTE_COLOR)

def draw_phantom(draw, w, h):
    # Silenced tactical assault rifle
    draw.rectangle([(75, 32), (215, 52)], fill=SILHOUETTE_COLOR)
    # Integrated silencer barrel
    draw.rectangle([(215, 36), (280, 48)], fill=SILHOUETTE_COLOR)
    # Top Picatinny rail with reflex sight
    draw.polygon([(95, 20), (155, 20), (165, 32), (85, 32)], fill=SILHOUETTE_COLOR)
    # Ergonomic pistol grip
    draw.polygon([(95, 52), (128, 52), (115, 98), (88, 96)], fill=SILHOUETTE_COLOR)
    # Curved assault magazine
    draw.polygon([(145, 52), (175, 52), (162, 104), (138, 102)], fill=SILHOUETTE_COLOR)
    # Adjustable crane stock
    draw.polygon([(30, 34), (75, 32), (75, 60), (45, 74), (30, 70)], fill=SILHOUETTE_COLOR)

def draw_vandal(draw, w, h):
    # Iconic AK-style assault rifle
    draw.rectangle([(70, 34), (225, 50)], fill=SILHOUETTE_COLOR)
    # Long barrel + iconic front sight post
    draw.rectangle([(225, 38), (275, 46)], fill=SILHOUETTE_COLOR)
    draw.polygon([(260, 26), (265, 26), (268, 38), (258, 38)], fill=SILHOUETTE_COLOR)
    # Gas block tube
    draw.rectangle([(130, 28), (210, 34)], fill=SILHOUETTE_COLOR)
    # Curved AK banana magazine
    draw.polygon([(135, 50), (165, 50), (145, 108), (118, 104)], fill=SILHOUETTE_COLOR)
    # Pistol grip
    draw.polygon([(90, 50), (120, 50), (105, 96), (80, 94)], fill=SILHOUETTE_COLOR)
    # Classic wood/composite stock
    draw.polygon([(25, 36), (70, 34), (70, 62), (40, 78), (25, 74)], fill=SILHOUETTE_COLOR)

def draw_marshal(draw, w, h):
    # Lever action light sniper
    draw.rectangle([(65, 36), (275, 46)], fill=SILHOUETTE_COLOR)
    draw.rectangle([(275, 38), (295, 44)], fill=SILHOUETTE_COLOR)
    # Compact hunting scope
    draw.polygon([(115, 20), (195, 20), (190, 36), (120, 36)], fill=SILHOUETTE_COLOR)
    # Sleek traditional straight stock & lever loop
    draw.polygon([(20, 42), (85, 36), (85, 58), (50, 76), (20, 72)], fill=SILHOUETTE_COLOR)
    draw.ellipse([(85, 52), (105, 72)], outline=SILHOUETTE_COLOR, width=3)

def draw_operator(draw, w, h):
    # Massive high-caliber bolt-action sniper rifle
    draw.rectangle([(60, 32), (230, 54)], fill=SILHOUETTE_COLOR)
    # Heavy fluted barrel + huge tank brake
    draw.rectangle([(230, 38), (285, 48)], fill=SILHOUETTE_COLOR)
    draw.rectangle([(285, 34), (305, 52)], fill=SILHOUETTE_COLOR)
    # Massive high-magnification sniper scope
    draw.polygon([(95, 12), (195, 12), (205, 32), (85, 32)], fill=SILHOUETTE_COLOR)
    # Heavy thumbhole precision stock
    draw.polygon([(15, 32), (60, 32), (60, 68), (35, 82), (15, 78)], fill=SILHOUETTE_COLOR)
    # Pistol grip
    draw.polygon([(85, 54), (115, 54), (102, 98), (78, 96)], fill=SILHOUETTE_COLOR)
    # Large box magazine
    draw.polygon([(135, 54), (165, 54), (155, 95), (130, 95)], fill=SILHOUETTE_COLOR)
    # Folded bipod under front barrel
    draw.rectangle([(200, 54), (225, 58)], fill=SILHOUETTE_COLOR)

def draw_ares(draw, w, h):
    # Light machine gun
    draw.rectangle([(65, 32), (235, 54)], fill=SILHOUETTE_COLOR)
    draw.rectangle([(235, 38), (275, 48)], fill=SILHOUETTE_COLOR)
    # Top carry handle
    draw.polygon([(110, 18), (170, 18), (165, 32), (115, 32)], fill=SILHOUETTE_COLOR)
    # Box ammo pouch under receiver
    draw.rectangle([(120, 54), (165, 92)], fill=SILHOUETTE_COLOR)
    # Grip
    draw.polygon([(85, 54), (115, 54), (100, 96), (75, 94)], fill=SILHOUETTE_COLOR)
    # Heavy stock
    draw.polygon([(25, 32), (65, 32), (65, 68), (40, 80), (25, 76)], fill=SILHOUETTE_COLOR)

def draw_odin(draw, w, h):
    # Heavy rotary/high rate of fire machine gun
    draw.rectangle([(65, 28), (220, 56)], fill=SILHOUETTE_COLOR)
    # Shrouded perforated heavy barrel jacket
    draw.rectangle([(220, 34), (275, 50)], fill=SILHOUETTE_COLOR)
    draw.rectangle([(275, 30), (290, 54)], fill=SILHOUETTE_COLOR)
    # Huge under-mounted ammo drum / box
    draw.polygon([(110, 56), (175, 56), (170, 105), (115, 105)], fill=SILHOUETTE_COLOR)
    # Ergonomic rear control grip
    draw.polygon([(80, 56), (110, 56), (98, 98), (75, 96)], fill=SILHOUETTE_COLOR)
    # Massive reinforced combat stock
    draw.polygon([(20, 28), (65, 28), (65, 72), (38, 84), (20, 80)], fill=SILHOUETTE_COLOR)

# Generate Weapons
weapons = {
    'wep_classic.png': draw_classic,
    'wep_shorty.png': draw_shorty,
    'wep_frenzy.png': draw_frenzy,
    'wep_ghost.png': draw_ghost,
    'wep_sheriff.png': draw_sheriff,
    'wep_stinger.png': draw_stinger,
    'wep_spectre.png': draw_spectre,
    'wep_bucky.png': draw_bucky,
    'wep_judge.png': draw_judge,
    'wep_bulldog.png': draw_bulldog,
    'wep_guardian.png': draw_guardian,
    'wep_phantom.png': draw_phantom,
    'wep_vandal.png': draw_vandal,
    'wep_marshal.png': draw_marshal,
    'wep_operator.png': draw_operator,
    'wep_ares.png': draw_ares,
    'wep_odin.png': draw_odin,
}

for fname, func in weapons.items():
    img = Image.new('RGBA', (320, 120), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    func(d, 320, 120)
    img.save(os.path.join(out_dir, fname), 'PNG')

# Shields
def draw_light_shield(draw, size):
    cx, cy = size // 2, size // 2
    # Faceted shield outline
    pts = [(cx, cy - 42), (cx + 36, cy - 20), (cx + 30, cy + 26), (cx, cy + 46), (cx - 30, cy + 26), (cx - 36, cy - 20)]
    draw.polygon(pts, outline=SILHOUETTE_COLOR, width=4)
    # Inner tech chevron
    draw.polygon([(cx, cy - 22), (cx + 18, cy - 8), (cx + 14, cy + 16), (cx, cy + 28), (cx - 14, cy + 16), (cx - 18, cy - 8)], fill=SILHOUETTE_COLOR)

def draw_heavy_shield(draw, size):
    cx, cy = size // 2, size // 2
    pts = [(cx, cy - 46), (cx + 42, cy - 22), (cx + 36, cy + 28), (cx, cy + 50), (cx - 36, cy + 28), (cx - 42, cy - 22)]
    draw.polygon(pts, outline=ACCENT_COLOR, width=5)
    # Inner fortified layers
    draw.polygon([(cx, cy - 28), (cx + 25, cy - 12), (cx + 20, cy + 18), (cx, cy + 34), (cx - 20, cy + 18), (cx - 25, cy - 12)], fill=ACCENT_COLOR)

# Abilities
def draw_ability_barrier(draw, size):
    cx, cy = size // 2, size // 2
    # 4 vertical fortified crystal bars
    for i in range(4):
        x = cx - 36 + i * 24
        draw.polygon([(x, cy - 30), (x + 16, cy - 30), (x + 16, cy + 30), (x, cy + 30)], fill=ACCENT_COLOR)

def draw_ability_slow(draw, size):
    cx, cy = size // 2, size // 2
    draw.ellipse([(cx - 38, cy - 38), (cx + 38, cy + 38)], outline=ACCENT_COLOR, width=4)
    # Tri-blade vortex
    for angle in [0, 120, 240]:
        rad = math.radians(angle)
        rad2 = math.radians(angle + 40)
        p1 = (cx, cy)
        p2 = (cx + int(34 * math.cos(rad)), cy + int(34 * math.sin(rad)))
        p3 = (cx + int(24 * math.cos(rad2)), cy + int(24 * math.sin(rad2)))
        draw.polygon([p1, p2, p3], fill=ACCENT_COLOR)

def draw_ability_heal(draw, size):
    cx, cy = size // 2, size // 2
    # Heart / Medical cross
    draw.polygon([(cx - 10, cy - 32), (cx + 10, cy - 32), (cx + 10, cy + 32), (cx - 10, cy + 32)], fill=ACCENT_COLOR)
    draw.polygon([(cx - 32, cy - 10), (cx + 32, cy - 10), (cx + 32, cy + 10), (cx - 32, cy + 10)], fill=ACCENT_COLOR)

squares = {
    'shield_light.png': draw_light_shield,
    'shield_heavy.png': draw_heavy_shield,
    'ability_barrier.png': draw_ability_barrier,
    'ability_slow.png': draw_ability_slow,
    'ability_heal.png': draw_ability_heal,
}

for fname, func in squares.items():
    img = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    func(d, 128)
    img.save(os.path.join(out_dir, fname), 'PNG')

# Agent circular badges
def create_agent_badge(filename, primary_color, symbol_char):
    size = 128
    img = Image.new('RGBA', (size, size), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    cx, cy = size // 2, size // 2
    # Outer circle border
    d.ellipse([(8, 8), (size - 8, size - 8)], fill=(22, 34, 42, 230), outline=primary_color, width=4)
    # Agent symbol or letter
    d.ellipse([(24, 24), (size - 24, size - 24)], fill=(32, 48, 58, 200))
    # Characteristic shape
    d.polygon([(cx, 32), (cx + 26, 75), (cx, 68), (cx - 26, 75)], fill=primary_color)
    d.ellipse([(cx - 14, 76), (cx + 14, 98)], fill=primary_color)
    img.save(os.path.join(out_dir, filename), 'PNG')

create_agent_badge('agent_sage.png', (0, 227, 184, 255), 'S')
create_agent_badge('agent_pandale.png', (185, 75, 235, 255), 'P')
create_agent_badge('agent_shiro.png', (160, 220, 255, 255), 'J')
create_agent_badge('agent_xyz.png', (90, 110, 240, 255), 'O')
create_agent_badge('agent_brimop.png', (245, 140, 45, 255), 'B')

create_agent_badge('agent_phoenix.png', (255, 120, 50, 255), 'F')
create_agent_badge('agent_raze.png', (255, 180, 40, 255), 'R')
create_agent_badge('agent_sova.png', (80, 170, 255, 255), 'V')
create_agent_badge('agent_viper.png', (40, 220, 90, 255), 'V')
create_agent_badge('agent_cypher.png', (220, 200, 170, 255), 'C')

print('All 27 Valorant UI icons generated successfully!')
