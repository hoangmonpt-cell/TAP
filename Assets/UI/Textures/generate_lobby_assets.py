import os
import math
import random
from PIL import Image, ImageDraw, ImageFont, ImageFilter

out_dir = r'Assets/UI/Textures/Lobby'
os.makedirs(out_dir, exist_ok=True)

# ════════════════════════════════════════════════════════════════
# 1. TACTICAL LOBBY BACKGROUND (1920 x 1080)
# ════════════════════════════════════════════════════════════════
def generate_background():
    w, h = 1920, 1080
    im = Image.new('RGB', (w, h), (11, 17, 24))
    draw = ImageDraw.Draw(im)

    # Base gradient: dark blue/black
    for y in range(h):
        factor = y / h
        r = int(7 + 10 * factor)
        g = int(12 + 15 * factor)
        b = int(18 + 22 * factor)
        draw.line([(0, y), (w, y)], fill=(r, g, b))

    # Subtle tactical grid lines
    grid_overlay = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    g_draw = ImageDraw.Draw(grid_overlay)
    grid_step = 80
    for x in range(0, w, grid_step):
        g_draw.line([(x, 0), (x, h)], fill=(25, 45, 60, 25))
    for y in range(0, h, grid_step):
        g_draw.line([(0, y), (w, y)], fill=(25, 45, 60, 25))

    # Diagonal tactical accent lines
    for i in range(-5, 10):
        ox = i * 260
        g_draw.line([(ox, 0), (ox + 500, h)], fill=(40, 70, 95, 18), width=1)

    # Radiant golden rays originating from center bottom (x=960, y=780)
    cx, cy = 960, 780
    rays_overlay = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    r_draw = ImageDraw.Draw(rays_overlay)
    
    # Draw fan of powerful golden radiant rays matching Valorant lobby
    angles = [-82, -68, -54, -40, -28, -16, -6, 6, 16, 28, 40, 54, 68, 82]
    for ang in angles:
        rad = math.radians(ang - 90)
        length = 1300
        x2 = cx + length * math.cos(rad)
        y2 = cy + length * math.sin(rad)
        
        # Ray beam polygon
        spread = 38
        p1 = (cx, cy)
        p2 = (x2 - spread, y2)
        p3 = (x2 + spread, y2)
        r_draw.polygon([p1, p2, p3], fill=(217, 189, 116, 35))
        # Central brighter streak
        r_draw.line([(cx, cy), (x2, y2)], fill=(255, 230, 150, 90), width=3)

    # Core radiant flare at center
    glow = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    gl_draw = ImageDraw.Draw(glow)
    for radius in range(500, 30, -25):
        alpha = int(75 * (1.0 - radius / 500.0))
        gl_draw.ellipse([cx - radius, cy - int(radius*0.5) - 60, cx + radius, cy + int(radius*0.5) + 60], 
                        fill=(235, 195, 100, alpha))

    # Floating distant island silhouette on the bottom right (Ascent style)
    island_overlay = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    is_draw = ImageDraw.Draw(island_overlay)
    # Floating rock base
    base_points = [(1500, 920), (1620, 840), (1750, 835), (1880, 860), (1920, 900),
                   (1890, 960), (1760, 1020), (1630, 990), (1530, 950)]
    is_draw.polygon(base_points, fill=(18, 30, 42, 210))
    # Castle/tower structures on top
    is_draw.rectangle([(1660, 780), (1710, 840)], fill=(22, 38, 52, 220))
    is_draw.rectangle([(1720, 750), (1745, 835)], fill=(22, 38, 52, 220))
    # Spire
    is_draw.polygon([(1732, 710), (1725, 750), (1740, 750)], fill=(30, 50, 68, 230))
    # Small floating stones
    is_draw.polygon([(1440, 860), (1470, 850), (1465, 875), (1435, 870)], fill=(20, 34, 46, 190))
    is_draw.polygon([(1820, 810), (1845, 805), (1840, 825), (1815, 820)], fill=(20, 34, 46, 190))

    # Composite layers
    im.paste(Image.alpha_composite(grid_overlay, rays_overlay), (0, 0), grid_overlay)
    im.paste(glow, (0, 0), glow)
    im.paste(island_overlay, (0, 0), island_overlay)

    # Floating particles / dust
    random.seed(42)
    part_overlay = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    p_draw = ImageDraw.Draw(part_overlay)
    for _ in range(120):
        px = random.randint(300, 1620)
        py = random.randint(150, 950)
        sz = random.uniform(1.0, 3.5)
        bright = random.randint(120, 255)
        p_draw.ellipse([px, py, px + sz, py + sz], fill=(235, 210, 140, bright))
    im.paste(part_overlay, (0, 0), part_overlay)

    # Vignette
    vignette = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    v_draw = ImageDraw.Draw(vignette)
    for r in range(0, 180, 15):
        alpha = int(120 * (r / 180.0))
        v_draw.rectangle([(r*2, r), (w - r*2, h - r)], outline=(5, 8, 12, alpha), width=15)
    im.paste(vignette, (0, 0), vignette)

    im.save(os.path.join(out_dir, 'lobby_bg_tactical.jpg'), quality=92)
    print("Generated lobby_bg_tactical.jpg")

# ════════════════════════════════════════════════════════════════
# 2. PLAYER CARD ARTWORK (Chamber style: Seated reading book)
# ════════════════════════════════════════════════════════════════
def generate_player_card():
    w, h = 480, 720
    im = Image.new('RGB', (w, h), (18, 26, 36))
    draw = ImageDraw.Draw(im)

    # Warm opulent room background
    for y in range(h):
        fac = y / h
        r = int(24 + 18 * (1 - fac) + 5 * fac)
        g = int(22 + 14 * (1 - fac) + 8 * fac)
        b = int(28 + 10 * (1 - fac) + 14 * fac)
        draw.line([(0, y), (w, y)], fill=(r, g, b))

    # Bookshelf / luxury study background
    draw.rectangle([(30, 40), (140, 360)], fill=(32, 26, 22))
    for by in range(60, 350, 40):
        draw.line([(30, by), (140, by)], fill=(55, 45, 38), width=3)
        # book spines
        for bx in range(35, 135, 12):
            b_col = random.choice([(70, 40, 30), (45, 55, 65), (60, 50, 30), (80, 65, 40)])
            draw.rectangle([(bx, by - 32), (bx + 9, by - 2)], fill=b_col)

    # Window / Golden warm light from right
    light_overlay = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    l_draw = ImageDraw.Draw(light_overlay)
    l_draw.polygon([(320, 0), (w, 0), (w, 400), (220, 400)], fill=(240, 210, 140, 40))
    im.paste(light_overlay, (0, 0), light_overlay)

    # Seated Agent Body (Gentleman / Chamber)
    # Armchair back
    draw.polygon([(120, 180), (360, 180), (390, 480), (90, 480)], fill=(42, 28, 26))
    draw.polygon([(140, 195), (340, 195), (370, 470), (110, 470)], fill=(65, 38, 35))

    # Head and Hair
    # Face
    draw.polygon([(215, 180), (265, 180), (275, 235), (250, 275), (230, 275), (205, 235)], fill=(228, 190, 168))
    # Styled beard & mustache
    draw.polygon([(230, 252), (250, 252), (248, 275), (232, 275)], fill=(32, 24, 20))
    draw.polygon([(216, 242), (264, 242), (255, 255), (225, 255)], fill=(28, 20, 18))
    # Eyes & Eyebrows
    draw.line([(220, 202), (236, 200)], fill=(30, 22, 18), width=3)
    draw.line([(244, 200), (260, 202)], fill=(30, 22, 18), width=3)
    # Glasses (thin gold rims with subtle lens shine)
    draw.rectangle([(218, 206), (238, 224)], outline=(245, 215, 120), width=2)
    draw.rectangle([(242, 206), (262, 224)], outline=(245, 215, 120), width=2)
    draw.line([(238, 214), (242, 214)], fill=(245, 215, 120), width=2)
    draw.line([(222, 210), (230, 220)], fill=(255, 255, 255, 140), width=1)
    draw.line([(246, 210), (254, 220)], fill=(255, 255, 255, 140), width=1)

    # Tailored Vest and crisp white shirt
    # White collar
    draw.polygon([(228, 272), (252, 272), (260, 310), (220, 310)], fill=(245, 245, 248))
    # Golden Tie
    draw.polygon([(237, 285), (243, 285), (245, 360), (240, 375), (235, 360)], fill=(217, 189, 116))
    # Dark designer vest
    draw.polygon([(170, 310), (228, 305), (236, 420), (160, 460)], fill=(28, 34, 44))
    draw.polygon([(252, 305), (310, 310), (320, 460), (244, 420)], fill=(24, 30, 40))
    # Gold buttons & pocket watch chain
    draw.ellipse([237, 340, 243, 346], fill=(225, 195, 115))
    draw.ellipse([237, 370, 243, 376], fill=(225, 195, 115))
    draw.ellipse([237, 400, 243, 406], fill=(225, 195, 115))
    draw.arc([205, 370, 240, 410], 0, 180, fill=(217, 189, 116), width=2)

    # Arms holding an open book
    # Left arm & sleeve
    draw.polygon([(160, 320), (135, 410), (190, 430), (210, 380)], fill=(24, 30, 40))
    # Right arm & sleeve
    draw.polygon([(320, 320), (345, 410), (290, 430), (270, 380)], fill=(24, 30, 40))
    # Hands
    draw.ellipse([185, 415, 205, 435], fill=(225, 185, 165))
    draw.ellipse([275, 415, 295, 435], fill=(225, 185, 165))

    # The Book (open, golden trimmed pages)
    draw.polygon([(195, 425), (240, 435), (238, 480), (190, 470)], fill=(238, 232, 218)) # Left page
    draw.polygon([(240, 435), (285, 425), (290, 470), (242, 480)], fill=(245, 240, 226)) # Right page
    draw.line([(240, 435), (240, 480)], fill=(90, 60, 40), width=3) # Spine
    # Book cover edges
    draw.polygon([(186, 428), (195, 425), (190, 472), (182, 474)], fill=(120, 32, 35))
    draw.polygon([(285, 425), (294, 428), (298, 474), (290, 472)], fill=(120, 32, 35))
    # Text lines on book
    for ty in range(440, 466, 5):
        draw.line([(202, ty), (230, ty)], fill=(140, 130, 120), width=1)
        draw.line([(248, ty), (278, ty)], fill=(140, 130, 120), width=1)

    # Slanted legs / pinstripe trousers
    draw.polygon([(150, 470), (230, 470), (225, 620), (135, 620)], fill=(20, 24, 32))
    draw.polygon([(250, 470), (330, 470), (345, 620), (255, 620)], fill=(18, 22, 28))

    # Bottom gradient overlay (fade to dark navy for UI text)
    fade = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    f_draw = ImageDraw.Draw(fade)
    for y in range(420, h):
        fac = (y - 420) / (h - 420)
        alpha = int(255 * (fac ** 1.3))
        f_draw.line([(0, y), (w, y)], fill=(11, 18, 25, alpha))
    im.paste(fade, (0, 0), fade)

    # Sleek cyan / gold framing accents on card
    card_border = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    cb_draw = ImageDraw.Draw(card_border)
    # Corner brackets
    # Top-Left
    cb_draw.line([(10, 10), (50, 10)], fill=(217, 189, 116, 220), width=2)
    cb_draw.line([(10, 10), (10, 50)], fill=(217, 189, 116, 220), width=2)
    # Top-Right
    cb_draw.line([(w-50, 10), (w-10, 10)], fill=(217, 189, 116, 220), width=2)
    cb_draw.line([(w-10, 10), (w-10, 50)], fill=(217, 189, 116, 220), width=2)
    # Subtle inner border
    cb_draw.rectangle([(6, 6), (w-6, h-6)], outline=(57, 230, 208, 60), width=1)
    im.paste(card_border, (0, 0), card_border)

    im.save(os.path.join(out_dir, 'player_card_chamber.jpg'), quality=95)
    print("Generated player_card_chamber.jpg")

# ════════════════════════════════════════════════════════════════
# 3. MODE BANNER (Ascent / Đấu Trường) (400 x 200)
# ════════════════════════════════════════════════════════════════
def generate_mode_banner():
    w, h = 400, 200
    im = Image.new('RGB', (w, h), (16, 28, 38))
    draw = ImageDraw.Draw(im)

    # Sky gradient (Italian blue with warm horizon)
    for y in range(120):
        fac = y / 120.0
        r = int(35 + 40 * fac)
        g = int(60 + 50 * fac)
        b = int(100 + 40 * fac)
        draw.line([(0, y), (w, y)], fill=(r, g, b))

    # Ascent Venetian Campanile Tower & Architecture
    # Courtyard ground
    draw.polygon([(0, 120), (w, 110), (w, h), (0, h)], fill=(45, 52, 60))
    # Mid courtyard bricks & arches
    draw.rectangle([(140, 50), (220, 150)], fill=(65, 75, 85))
    draw.polygon([(130, 50), (180, 15), (230, 50)], fill=(120, 45, 38)) # Roof
    # Left wall
    draw.rectangle([(20, 80), (120, 160)], fill=(55, 62, 70))
    # Arches
    draw.arc([160, 85, 200, 135], 180, 360, fill=(28, 34, 40), width=4)
    draw.rectangle([(160, 110), (200, 150)], fill=(28, 34, 40))

    # Dark gradient overlay for text readability
    grad = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    g_draw = ImageDraw.Draw(grad)
    for y in range(h):
        fac = y / float(h)
        alpha = int(180 * fac + 40)
        g_draw.line([(0, y), (w, y)], fill=(10, 16, 24, alpha))
    im.paste(grad, (0, 0), grad)

    # Frame
    draw.rectangle([(0, 0), (w-1, h-1)], outline=(57, 230, 208, 120), width=2)
    im.save(os.path.join(out_dir, 'mode_banner_ascent.jpg'), quality=90)
    print("Generated mode_banner_ascent.jpg")

# ════════════════════════════════════════════════════════════════
# 4. NEWS BANNERS
# ════════════════════════════════════════════════════════════════
def generate_news_banners():
    # 1. Featured Collection Banner (360 x 220)
    w, h = 360, 220
    im = Image.new('RGB', (w, h), (14, 22, 30))
    draw = ImageDraw.Draw(im)
    
    # Sleek radial neon cyan backdrop
    for y in range(h):
        fac = y / h
        draw.line([(0, y), (w, y)], fill=(int(12 + 15*fac), int(20 + 35*fac), int(35 + 45*fac)))
    
    # Futuristic cyan energy beam
    for rad in range(160, 20, -20):
        alpha = int(40 * (1 - rad/160.0))
        overlay = Image.new('RGBA', (w, h), (0, 0, 0, 0))
        od = ImageDraw.Draw(overlay)
        od.ellipse([w//2 - rad, h//2 - rad//2, w//2 + rad, h//2 + rad//2], fill=(57, 230, 208, alpha))
        im.paste(overlay, (0, 0), overlay)

    # Floating weapon silhouettes (Vandal & Operator)
    # Vandal
    draw.polygon([(60, 75), (280, 65), (290, 80), (220, 95), (120, 95), (80, 125), (60, 120)], fill=(235, 245, 250))
    draw.line([(90, 85), (260, 75)], fill=(57, 230, 208), width=3) # Glowing line
    # Ghost pistol
    draw.polygon([(110, 125), (240, 120), (245, 135), (200, 145), (140, 145), (120, 165), (105, 160)], fill=(220, 230, 240))
    draw.line([(130, 135), (230, 130)], fill=(57, 230, 208), width=2)

    # Bottom bar for text
    bot = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    b_draw = ImageDraw.Draw(bot)
    b_draw.rectangle([(0, 160), (w, h)], fill=(10, 16, 22, 230))
    b_draw.line([(0, 160), (w, 160)], fill=(57, 230, 208, 160), width=1)
    im.paste(bot, (0, 0), bot)
    im.save(os.path.join(out_dir, 'news_featured_weapons.jpg'), quality=90)

    # 2. Challenge Glitch Banner (360 x 140)
    w, h = 360, 140
    im = Image.new('RGB', (w, h), (18, 14, 24))
    draw = ImageDraw.Draw(im)
    # Dark purple/red sci-fi grid
    for x in range(0, w, 20):
        draw.line([(x, 0), (x, h)], fill=(35, 20, 42), width=1)
    for y in range(0, h, 20):
        draw.line([(0, y), (w, y)], fill=(35, 20, 42), width=1)
    # Cybernetic glitch bars
    draw.rectangle([(20, 30), (120, 45)], fill=(255, 70, 85))
    draw.rectangle([(140, 35), (260, 42)], fill=(57, 230, 208))
    draw.rectangle([(60, 65), (200, 75)], fill=(255, 70, 85))
    draw.rectangle([(220, 70), (320, 80)], fill=(57, 230, 208))
    # Spike graphic icon
    draw.polygon([(290, 25), (325, 45), (325, 85), (290, 105), (255, 85), (255, 45)], outline=(255, 70, 85), width=2)
    draw.line([(290, 25), (290, 105)], fill=(255, 70, 85), width=2)
    # Frame
    draw.rectangle([(0, 0), (w-1, h-1)], outline=(255, 70, 85, 140), width=1)
    im.save(os.path.join(out_dir, 'news_challenge_glitch.jpg'), quality=90)

    # 3. VCT Tournament Banner (360 x 140)
    w, h = 360, 140
    im = Image.new('RGB', (w, h), (24, 10, 12))
    draw = ImageDraw.Draw(im)
    # Red stage floodlights
    draw.polygon([(0, 0), (120, 0), (180, h), (40, h)], fill=(75, 18, 24))
    draw.polygon([(240, 0), (360, 0), (320, h), (180, h)], fill=(75, 18, 24))
    # Host / Player silhouettes
    draw.ellipse([80, 50, 110, 80], fill=(200, 180, 170)) # Host 1 head
    draw.polygon([(70, 80), (120, 80), (130, h), (60, h)], fill=(30, 24, 28))
    draw.ellipse([250, 50, 280, 80], fill=(200, 180, 170)) # Host 2 head
    draw.polygon([(240, 80), (290, 80), (300, h), (230, h)], fill=(30, 24, 28))
    # VCT Spark logo in center
    draw.polygon([(180, 30), (195, 60), (180, 90), (165, 60)], fill=(255, 70, 85))
    draw.line([(140, 60), (220, 60)], fill=(255, 70, 85), width=3)
    # Frame
    draw.rectangle([(0, 0), (w-1, h-1)], outline=(255, 70, 85, 160), width=1)
    im.save(os.path.join(out_dir, 'news_vct_tournament.jpg'), quality=90)
    print("Generated news banners")

# ════════════════════════════════════════════════════════════════
# 5. UI ICONS & BADGES (Clean Transparent PNGs)
# ════════════════════════════════════════════════════════════════
def generate_ui_icons():
    # 1. Level 81 Badge (80 x 80)
    im = Image.new('RGBA', (80, 80), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    # Octagon / Shield outer ring
    pts = [(40, 4), (68, 16), (76, 44), (58, 72), (40, 76), (22, 72), (4, 44), (12, 16)]
    draw.polygon(pts, fill=(16, 26, 36, 240), outline=(217, 189, 116, 255), width=2)
    # Inner ring
    pts_in = [(40, 12), (60, 20), (66, 44), (52, 64), (40, 68), (28, 64), (14, 44), (20, 20)]
    draw.polygon(pts_in, outline=(57, 230, 208, 180), width=1)
    # Number "81"
    # 8
    draw.ellipse([27, 26, 39, 39], outline=(245, 245, 245), width=2)
    draw.ellipse([26, 37, 40, 52], outline=(245, 245, 245), width=2)
    # 1
    draw.line([(48, 29), (51, 26), (51, 52)], fill=(245, 245, 245), width=2)
    draw.line([(45, 52), (56, 52)], fill=(245, 245, 245), width=2)
    im.save(os.path.join(out_dir, 'badge_level_81.png'))

    # 2. Valorant / V-Strike Logo (64 x 64)
    im = Image.new('RGBA', (64, 64), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    # Left slash
    draw.polygon([(14, 12), (28, 12), (18, 52), (4, 52)], fill=(255, 70, 85, 255))
    # Right chevron slash
    draw.polygon([(34, 12), (58, 12), (46, 52), (32, 52)], fill=(245, 245, 245, 255))
    im.save(os.path.join(out_dir, 'icon_vstrike_logo.png'))

    # 3. Plus Icon (for empty slots) (48 x 48)
    im = Image.new('RGBA', (48, 48), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    draw.line([(24, 12), (24, 36)], fill=(180, 205, 220, 190), width=3)
    draw.line([(12, 24), (36, 24)], fill=(180, 205, 220, 190), width=3)
    im.save(os.path.join(out_dir, 'icon_plus.png'))

    # 4. Connection / Wifi bars (40 x 40)
    im = Image.new('RGBA', (40, 40), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    draw.rectangle([(8, 26), (12, 34)], fill=(57, 230, 208, 255))
    draw.rectangle([(16, 20), (20, 34)], fill=(57, 230, 208, 255))
    draw.rectangle([(24, 14), (28, 34)], fill=(57, 230, 208, 255))
    draw.rectangle([(32, 8), (36, 34)], fill=(57, 230, 208, 255))
    im.save(os.path.join(out_dir, 'icon_wifi_bars.png'))

    # 5. Microphone icon (40 x 40)
    im = Image.new('RGBA', (40, 40), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    draw.rectangle([(16, 10), (24, 24)], fill=(245, 245, 245))
    draw.ellipse([16, 6, 24, 14], fill=(245, 245, 245))
    draw.ellipse([16, 20, 24, 26], fill=(245, 245, 245))
    draw.arc([12, 14, 28, 28], 0, 180, fill=(245, 245, 245), width=2)
    draw.line([(20, 28), (20, 34)], fill=(245, 245, 245), width=2)
    draw.line([(14, 34), (26, 34)], fill=(245, 245, 245), width=2)
    im.save(os.path.join(out_dir, 'icon_mic.png'))

    # 6. Currency VP (Valorant Point V) (32 x 32)
    im = Image.new('RGBA', (32, 32), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    draw.polygon([(6, 8), (14, 8), (16, 24), (8, 24)], fill=(255, 70, 85))
    draw.polygon([(18, 8), (26, 8), (24, 24), (16, 24)], fill=(245, 245, 245))
    im.save(os.path.join(out_dir, 'curr_vp.png'))

    # 7. Currency Radianite Point (32 x 32)
    im = Image.new('RGBA', (32, 32), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    # Glowing Orange-gold diamond
    draw.polygon([(16, 4), (27, 16), (16, 28), (5, 16)], fill=(230, 130, 40), outline=(255, 190, 80), width=2)
    draw.line([(16, 7), (16, 25)], fill=(255, 220, 140), width=2)
    im.save(os.path.join(out_dir, 'curr_rad.png'))

    # 8. Currency Creds (Kingdom Creds) (32 x 32)
    im = Image.new('RGBA', (32, 32), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    # Golden polygon
    draw.ellipse([4, 4, 28, 28], outline=(217, 189, 116), width=2)
    draw.polygon([(16, 8), (24, 16), (16, 24), (8, 16)], fill=(217, 189, 116))
    im.save(os.path.join(out_dir, 'curr_creds.png'))

    # 9. 18+ Badge (72 x 36)
    im = Image.new('RGBA', (72, 36), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    draw.rectangle([(2, 2), (69, 33)], fill=(24, 20, 10, 220), outline=(217, 189, 116, 255), width=2)
    # "18+"
    # 1
    draw.line([(18, 10), (18, 26)], fill=(217, 189, 116), width=2)
    # 8
    draw.ellipse([26, 10, 38, 18], outline=(217, 189, 116), width=2)
    draw.ellipse([25, 17, 39, 26], outline=(217, 189, 116), width=2)
    # +
    draw.line([(48, 14), (48, 22)], fill=(217, 189, 116), width=2)
    draw.line([(44, 18), (52, 18)], fill=(217, 189, 116), width=2)
    im.save(os.path.join(out_dir, 'badge_18plus.png'))

    # 10. Left panel action icons: Practice, Party Code, Lock, Leave
    # Practice Target (36 x 36)
    im = Image.new('RGBA', (36, 36), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    draw.ellipse([6, 6, 30, 30], outline=(167, 178, 186), width=2)
    draw.ellipse([12, 12, 24, 24], outline=(167, 178, 186), width=2)
    draw.ellipse([16, 16, 20, 20], fill=(167, 178, 186))
    im.save(os.path.join(out_dir, 'icon_practice.png'))

    # Party Code / Chat (36 x 36)
    im = Image.new('RGBA', (36, 36), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    draw.polygon([(6, 8), (30, 8), (30, 24), (16, 24), (10, 30), (10, 24), (6, 24)], fill=(167, 178, 186))
    draw.ellipse([11, 14, 15, 18], fill=(16, 28, 38))
    draw.ellipse([17, 14, 21, 18], fill=(16, 28, 38))
    draw.ellipse([23, 14, 27, 18], fill=(16, 28, 38))
    im.save(os.path.join(out_dir, 'icon_party_code.png'))

    # Party Closed / Lock (36 x 36)
    im = Image.new('RGBA', (36, 36), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    draw.arc([11, 6, 25, 20], 180, 360, fill=(167, 178, 186), width=2)
    draw.rectangle([(9, 16), (27, 30)], fill=(167, 178, 186))
    draw.ellipse([16, 20, 20, 24], fill=(16, 28, 38))
    draw.line([(18, 22), (18, 27)], fill=(16, 28, 38), width=2)
    im.save(os.path.join(out_dir, 'icon_party_lock.png'))

    # Leave Party / Exit Door (36 x 36)
    im = Image.new('RGBA', (36, 36), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    draw.line([(8, 6), (22, 6), (22, 30), (8, 30)], fill=(167, 178, 186), width=2)
    # Arrow pointing right
    draw.line([(16, 18), (30, 18)], fill=(167, 178, 186), width=2)
    draw.line([(24, 12), (30, 18), (24, 24)], fill=(167, 178, 186), width=2)
    im.save(os.path.join(out_dir, 'icon_leave_party.png'))

    # 11. Social Friend Avatars (50 x 50)
    agents_colors = [
        ("friend_reyna.png", (160, 45, 140)),
        ("friend_jett.png", (80, 190, 230)),
        ("friend_sova.png", (45, 95, 180)),
        ("friend_sage.png", (57, 230, 180)),
        ("friend_phoenix.png", (245, 120, 40)),
    ]
    for fn, col in agents_colors:
        im = Image.new('RGBA', (50, 50), (0, 0, 0, 0))
        draw = ImageDraw.Draw(im)
        draw.ellipse([2, 2, 47, 47], fill=(22, 32, 44), outline=col, width=2)
        # Agent silhouette
        draw.ellipse([16, 10, 33, 27], fill=col)
        draw.polygon([(10, 44), (39, 44), (34, 30), (15, 30)], fill=col)
        im.save(os.path.join(out_dir, fn))

    print("Generated all UI icons")

if __name__ == '__main__':
    generate_background()
    generate_player_card()
    generate_mode_banner()
    generate_news_banners()
    generate_ui_icons()
    print("ALL LOBBY ASSETS CREATED SUCCESSFULLY!")
