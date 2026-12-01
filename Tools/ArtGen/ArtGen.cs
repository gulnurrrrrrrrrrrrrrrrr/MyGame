// Rabbit Adventure art generator (System.Drawing, C# 5).
// Run: powershell -File Tools/ArtGen/build.ps1  -> writes PNGs into Assets/.
// Every sprite is drawn in one cartoon style: dark plum outline, soft shading, spring palette.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

public static class ArtGen
{
    // ---------- palette ----------
    static Color H(string hex, int a = 255)
    {
        int v = Convert.ToInt32(hex.TrimStart('#'), 16);
        return Color.FromArgb(a, (v >> 16) & 255, (v >> 8) & 255, v & 255);
    }
    static readonly Color OUT = H("#2A1F33");
    static readonly Color SKY_T = H("#5DB8EE"), SKY_B = H("#D6F1FF");
    static readonly Color HILL_FAR = H("#A9D9B9"), HILL_FAR_L = H("#C3E8CC");
    static readonly Color HILL_MID = H("#86C878"), HILL_MID_D = H("#6BB35F");
    static readonly Color GRASS = H("#3F8F62"), GRASS_L = H("#6CBF7E"), GRASS_D = H("#245A48");
    static readonly Color DIRT = H("#7E5A6E"), DIRT_D = H("#5E4058"), DIRT_L = H("#A07A8C"), DIRT_DD = H("#432C42");
    static readonly Color WOOD = H("#9A6A62"), WOOD_D = H("#6C4448"), WOOD_L = H("#C29086");
    static readonly Color STONE = H("#959CC6"), STONE_D = H("#666D9E"), STONE_L = H("#C4C9EA");
    static readonly Color WHITE = H("#FFF9F1"), CREAM_SH = H("#E9DCCF"), PINK = H("#F6A3B5"), PINK_D = H("#E07A92");
    static readonly Color SCARF = H("#FF7A30"), SCARF_D = H("#D9561A");
    static readonly Color WOLF = H("#8E88AA"), WOLF_D = H("#655F82"), WOLF_L = H("#CFCADF"), WOLF_DD = H("#4E4866");
    static readonly Color BAND = H("#C93545"), BAND_D = H("#962433");
    static readonly Color GOLD = H("#FFD23F"), GOLD_D = H("#E39E19"), GOLD_L = H("#FFF0A6");
    static readonly Color CARROT = H("#FF8A2B"), LEAF = H("#58B946");

    static string root;

    public static void Run(string assetsDir)
    {
        root = assetsDir;
        Directory.CreateDirectory(P("Art/Visual"));
        Directory.CreateDirectory(P("Art/Visual/Decor"));
        Environment_();
        Decor();
        Items();
        Ui();
        // match the pixel-art background: 4x4 px blocks, hard alpha edges
        foreach (var f in new[] { "Art/Visual/ground.png", "Art/Visual/soil.png", "Art/Visual/platform.png", "Art/Visual/platform_under.png",
            "Art/Visual/wall.png", "Art/Visual/exit_door.png", "Art/Visual/heart.png", "Art/Visual/rock.png", "Art/Visual/bomb.png",
            "Art/Visual/shot_carrot.png", "Art/Visual/shot_enemy.png", "Art/Visual/fireball.png",
            "Art/Visual/Decor/bush.png", "Art/Visual/Decor/flowers.png", "Art/Visual/Decor/tuft.png", "Art/Visual/Decor/mushroom.png", "Art/Visual/Decor/stone.png",
            "Sprites/coin_spin_6f.png", "Sprites/fire_6f.png" })
            Pixelate(f, 4);
        BossFromFox();
        MenuBackground("Art/Visual/menu_bg.png", false);
        MenuBackground("Art/Visual/win_bg.png", true);
    }

    // downsample by k (average, premultiplied), hard alpha, then scale back up with nearest neighbour:
    // same texture size, so sprite rects and 9-slice borders stay valid
    static void Pixelate(string rel, int k)
    {
        Bitmap src = Load(rel);
        int w = src.Width, h = src.Height;
        var dst = NewBmp(w, h);
        for (int by = 0; by < h; by += k)
            for (int bx = 0; bx < w; bx += k)
            {
                float r = 0, g = 0, b = 0, a = 0; int n = 0;
                for (int y = by; y < Math.Min(by + k, h); y++)
                    for (int x = bx; x < Math.Min(bx + k, w); x++)
                    {
                        var c = src.GetPixel(x, y); float al = c.A / 255f;
                        r += c.R * al; g += c.G * al; b += c.B * al; a += al; n++;
                    }
                Color o = Color.Transparent;
                if (a / n >= 0.45f) o = Color.FromArgb(255, (int)(r / a), (int)(g / a), (int)(b / a));
                for (int y = by; y < Math.Min(by + k, h); y++)
                    for (int x = bx; x < Math.Min(bx + k, w); x++) dst.SetPixel(x, y, o);
            }
        src.Dispose();
        Save(dst, rel);
    }

    // the Wolf King becomes the Fox King: a stance frame of the fox, facing left, with a crown
    static void BossFromFox()
    {
        using (var sheet = Load("Art/Characters/fox.png"))
        using (var b = NewBmp(64, 72))
        {
            var g = Graphics.FromImage(b);
            g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half;
            // frame row 3, column 0 (pitch 65): feet are 8 px above the frame bottom -> put them on the last row
            g.TranslateTransform(64, 0); g.ScaleTransform(-1, 1);
            g.DrawImage(sheet, new Rectangle(0, 16, 64, 64), new Rectangle(0, 195, 64, 64), GraphicsUnit.Pixel);
            g.ResetTransform();
            // find the head top to sit the crown on it
            int top = 0, cx = 32;
            for (int y = 0; y < 72 && top == 0; y++) for (int x = 0; x < 64; x++) if (b.GetPixel(x, y).A > 0) { top = y; cx = x; break; }
            Color gold = GOLD, goldD = GOLD_D, ruby = H("#E8323C");
            int y0 = Math.Max(top - 6, 0), x0 = Math.Max(cx - 6, 0);
            for (int x = 0; x < 13; x++) { b.SetPixel(x0 + x, y0 + 5, goldD); b.SetPixel(x0 + x, y0 + 4, gold); b.SetPixel(x0 + x, y0 + 3, gold); }
            foreach (int x in new[] { 0, 6, 12 }) { b.SetPixel(x0 + x, y0 + 2, gold); b.SetPixel(x0 + x, y0 + 1, gold); b.SetPixel(x0 + x, y0, GOLD_L); }
            foreach (int x in new[] { 3, 9 }) b.SetPixel(x0 + x, y0 + 2, gold);
            b.SetPixel(x0 + 6, y0 + 3, ruby);
            g.Dispose();
            Save(new Bitmap(b), "Art/Visual/boss.png");
        }
    }

    static void Ui()
    {
        // white rounded button with outline and a darker lip; Unity tints it with the Button colour
        using (var b = NewBmp(128, 128))
        {
            var g = G(b);
            Fill(g, RRect(6, 14, 116, 108, 28), H("#CFC6BC"));
            Fill(g, RRect(6, 6, 116, 100, 28), H("#FFFFFF"));
            using (var pen = new Pen(OUT, 5)) g.DrawPath(pen, RRect(6, 6, 116, 116, 28));
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/ui_button.png");
        }
    }

    static Bitmap Load(string rel) { return new Bitmap(P(rel)); }
    static Bitmap Cell(Bitmap sheet, int i, int w, int h) { return sheet.Clone(new Rectangle(i * w, 0, w, h), PixelFormat.Format32bppArgb); }

    // menu / win background: only the pixel sky picture, nothing drawn on top
    static void MenuBackground(string rel, bool win)
    {
        const int W = 1920, Hh = 1080;
        using (var b = NewBmp(W, Hh))
        {
            var g = Graphics.FromImage(b);
            g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half;
            using (var sky = Load("Art/Visual/bg_pixel.png")) g.DrawImage(sky, 0, -420, 1920, 1920);
            g.Dispose(); Save(new Bitmap(b), rel);
        }
    }

    static string P(string rel) { return Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar)); }

    // ---------- helpers ----------
    static Bitmap NewBmp(int w, int h) { return new Bitmap(w, h, PixelFormat.Format32bppArgb); }
    static Graphics G(Bitmap b)
    {
        var g = Graphics.FromImage(b);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.CompositingQuality = CompositingQuality.HighQuality;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        return g;
    }
    static void Save(Bitmap b, string rel) { b.Save(P(rel), ImageFormat.Png); b.Dispose(); }

    static GraphicsPath Ell(float cx, float cy, float rx, float ry, float deg = 0)
    {
        var p = new GraphicsPath();
        p.AddEllipse(cx - rx, cy - ry, rx * 2, ry * 2);
        if (deg != 0) { var m = new Matrix(); m.RotateAt(deg, new PointF(cx, cy)); p.Transform(m); }
        return p;
    }
    static GraphicsPath RRect(float x, float y, float w, float h, float r)
    {
        var p = new GraphicsPath();
        r = Math.Min(r, Math.Min(w, h) / 2f);
        if (r <= 0.5f) { p.AddRectangle(new RectangleF(x, y, w, h)); return p; }
        float d = r * 2;
        p.AddArc(x, y, d, d, 180, 90);
        p.AddArc(x + w - d, y, d, d, 270, 90);
        p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
        p.AddArc(x, y + h - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
    static GraphicsPath Poly(params float[] xy)
    {
        var pts = new PointF[xy.Length / 2];
        for (int i = 0; i < pts.Length; i++) pts[i] = new PointF(xy[i * 2], xy[i * 2 + 1]);
        var p = new GraphicsPath(); p.AddPolygon(pts); return p;
    }
    static GraphicsPath Blob(PointF[] pts, float tension = 0.5f)
    {
        var p = new GraphicsPath(); p.AddClosedCurve(pts, tension); return p;
    }
    // outline + fill (outline drawn first so it sits outside the fill)
    static void Shape(Graphics g, GraphicsPath p, Color fill, float ow)
    {
        if (ow > 0) using (var pen = new Pen(OUT, ow * 2) { LineJoin = LineJoin.Round }) g.DrawPath(pen, p);
        using (var br = new SolidBrush(fill)) g.FillPath(br, p);
    }
    static void Fill(Graphics g, GraphicsPath p, Color c) { using (var br = new SolidBrush(c)) g.FillPath(br, p); }
    static void Line(Graphics g, Color c, float w, float x1, float y1, float x2, float y2)
    {
        using (var pen = new Pen(c, w) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawLine(pen, x1, y1, x2, y2);
    }
    static void Arc(Graphics g, Color c, float w, float cx, float cy, float rx, float ry, float start, float sweep)
    {
        using (var pen = new Pen(c, w) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawArc(pen, cx - rx, cy - ry, rx * 2, ry * 2, start, sweep);
    }
    // shading inside a shape: clip, draw a shifted darker copy
    static void Shade(Graphics g, GraphicsPath shape, GraphicsPath shadow, Color c)
    {
        var st = g.Save(); g.SetClip(shape, CombineMode.Intersect); Fill(g, shadow, c); g.Restore(st);
    }
    static Color A(Color c, int a) { return Color.FromArgb(a, c); }
    static Color Mix(Color a, Color b, float t)
    {
        return Color.FromArgb((int)(a.A + (b.A - a.A) * t), (int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
    }
    static float Rad(float d) { return d * (float)Math.PI / 180f; }

    // ================= ENVIRONMENT =================
    static void Environment_()
    {
        // --- sky: vertical gradient, stretched by the renderer ---
        using (var b = NewBmp(16, 256))
        {
            var g = G(b);
            using (var br = new LinearGradientBrush(new Rectangle(0, 0, 16, 256), SKY_T, SKY_B, 90f))
                g.FillRectangle(br, 0, 0, 16, 256);
            g.Dispose();
            Save(new Bitmap(b), "Art/Visual/bg_sky.png");
        }

        // --- sun ---
        using (var b = NewBmp(256, 256))
        {
            var g = G(b);
            for (int i = 6; i >= 1; i--) Fill(g, Ell(128, 128, 40 + i * 14, 40 + i * 14), A(H("#FFF6C8"), 18));
            Fill(g, Ell(128, 128, 44, 44), H("#FFF1A8"));
            Fill(g, Ell(128, 128, 36, 36), H("#FFF8D8"));
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/bg_sun.png");
        }

        // --- clouds (3 shapes) ---
        for (int k = 0; k < 3; k++)
        {
            using (var b = NewBmp(320, 160))
            {
                var g = G(b);
                var rnd = new Random(11 + k);
                var path = new GraphicsPath(FillMode.Winding);
                int n = 4 + k;
                for (int i = 0; i < n; i++)
                {
                    float t = i / (float)(n - 1);
                    float cx = 50 + t * 220, r = 30 + (float)Math.Sin(t * Math.PI) * 32 + rnd.Next(0, 10);
                    path.AddEllipse(cx - r, 118 - r * 1.2f - 4, r * 2, r * 2);
                }
                path.AddRectangle(new RectangleF(50, 100, 220, 30));
                var reg = new Region(path);
                using (var br = new SolidBrush(H("#B9DDF2"))) { var st = g.Save(); g.TranslateTransform(0, 8); g.FillRegion(br, reg); g.Restore(st); }
                using (var br = new SolidBrush(H("#FFFFFF", 250))) g.FillRegion(br, reg);
                using (var br = new SolidBrush(H("#E4F3FC"))) { var st = g.Save(); g.SetClip(reg, CombineMode.Replace); g.FillRectangle(br, 0, 112, 320, 40); g.Restore(st); }
                g.Dispose(); Save(new Bitmap(b), "Art/Visual/bg_cloud" + k + ".png");
            }
        }

        // --- far hills, tileable 1024 wide ---
        Hills("Art/Visual/bg_hills_far.png", 1024, 256, 150, new[] { 1, 2, 5 }, new[] { 38f, 20f, 8f }, HILL_FAR, HILL_FAR_L, false, 3);
        // --- near hills with trees, tileable ---
        Hills("Art/Visual/bg_hills_near.png", 1024, 320, 150, new[] { 2, 3, 7 }, new[] { 30f, 18f, 6f }, HILL_MID, H("#9CD68A"), true, 7);

        // --- ground tile (9-slice: L16 R16 T44 B0), 128 px = 1 unit ---
        using (var b = NewBmp(128, 128))
        {
            var g = G(b);
            g.FillRectangle(new SolidBrush(DIRT), 0, 0, 128, 128);
            var rnd = new Random(5);
            // soil stripes and pebbles, wrapped so the tile repeats with no seam
            for (int i = 0; i < 9; i++)
            {
                float x = rnd.Next(16, 112), y = rnd.Next(52, 120), rx = rnd.Next(5, 10), ry = rx * 0.7f;
                Color c = i % 3 == 0 ? DIRT_L : DIRT_D;
                for (int dy = -88; dy <= 88; dy += 88)
                {
                    float yy = y + dy; if (yy < 40) continue;
                    if (i % 3 == 0) { Fill(g, Ell(x, yy, rx * 0.6f, ry * 0.6f), DIRT_L); }
                    else { Fill(g, Ell(x, yy, rx, ry), A(DIRT_D, 200)); Fill(g, Ell(x - 1, yy - 2, rx * 0.5f, ry * 0.4f), A(DIRT_L, 120)); }
                }
            }
            // grass band with scalloped bottom edge (period 32 px so it tiles)
            var grass = new GraphicsPath();
            var pts = new List<PointF>();
            pts.Add(new PointF(-2, 0));
            pts.Add(new PointF(130, 0));
            for (int x = 130; x >= -2; x -= 2)
            {
                float y = 30 + 7f * (float)Math.Abs(Math.Sin(x / 32f * Math.PI));
                pts.Add(new PointF(x, y));
            }
            grass.AddPolygon(pts.ToArray());
            using (var pen = new Pen(GRASS_D, 6)) g.DrawPath(pen, grass);
            Fill(g, grass, GRASS);
            // lighter top strip and blades
            g.FillRectangle(new SolidBrush(GRASS_L), 0, 0, 128, 10);
            for (int x = 0; x < 128; x += 16) Fill(g, Ell(x + 8, 10, 7, 4), GRASS_L);
            for (int x = 4; x < 128; x += 16) Line(g, GRASS_D, 2, x, 22, x + 2, 16);
            // dark outline line on the very top
            g.FillRectangle(new SolidBrush(OUT), 0, 0, 128, 3);
            // side outlines (borders L/R)
            g.FillRectangle(new SolidBrush(OUT), 0, 0, 4, 128);
            g.FillRectangle(new SolidBrush(OUT), 124, 0, 4, 128);
            g.FillRectangle(new SolidBrush(GRASS_D), 4, 3, 3, 34);
            g.FillRectangle(new SolidBrush(GRASS_D), 121, 3, 3, 34);
            g.FillRectangle(new SolidBrush(DIRT_D), 4, 40, 5, 88);
            g.FillRectangle(new SolidBrush(DIRT_D), 119, 40, 5, 88);
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/ground.png");
        }

        // --- deep soil (fills the space under the ground to the bottom of the screen) ---
        using (var b = NewBmp(128, 128))
        {
            var g = G(b);
            g.FillRectangle(new SolidBrush(DIRT_D), 0, 0, 128, 128);
            var rnd = new Random(9);
            for (int i = 0; i < 8; i++)
            {
                float x = rnd.Next(14, 114), y = rnd.Next(0, 128), r = rnd.Next(4, 9);
                for (int dy = -128; dy <= 128; dy += 128) { Fill(g, Ell(x, y + dy, r, r * 0.7f), A(DIRT_DD, 200)); Fill(g, Ell(x - 1, y + dy - 1, r * 0.4f, r * 0.3f), A(DIRT, 160)); }
            }
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/soil.png");
        }

        // --- floating platform top (9-slice L20 R20), 128x32 = 1 x 0.25 units = its collider ---
        using (var b = NewBmp(128, 32))
        {
            var g = G(b);
            var body = RRect(3, 3, 122, 26, 12);
            Shape(g, body, GRASS, 3);
            Shade(g, body, RRect(0, 17, 128, 20, 0), WOOD);
            Fill(g, RRect(0, 17, 128, 3, 0), GRASS_D);
            for (int x = 8; x < 128; x += 16) Fill(g, Ell(x, 17, 6, 3.5f), GRASS);
            g.FillRectangle(new SolidBrush(GRASS_L), 10, 5, 108, 4);
            for (int x = 28; x < 110; x += 32) Line(g, WOOD_D, 2, x, 24, x + 12, 24);
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/platform.png");
        }

        // --- earth underside of a floating platform (no collider), 128x48, 9-slice L32 R32 ---
        using (var b = NewBmp(128, 48))
        {
            var g = G(b);
            var pts = new List<PointF>();
            pts.Add(new PointF(4, 0)); pts.Add(new PointF(124, 0));
            for (int x = 124; x >= 4; x -= 2)
            {
                float edge = Math.Min(Math.Min(x - 4, 124 - x) / 28f, 1f);
                float y = 4 + edge * (24 + 6f * (float)Math.Sin(x / 32f * Math.PI * 2));
                pts.Add(new PointF(x, y));
            }
            var clump = new GraphicsPath(); clump.AddPolygon(pts.ToArray());
            Shape(g, clump, DIRT, 3);
            Shade(g, clump, RRect(0, 18, 128, 40, 0), DIRT_D);
            for (int x = 40; x < 100; x += 32) { Fill(g, Ell(x, 10, 4, 3), DIRT_L); Line(g, H("#8A6A4A"), 2, x + 10, 20, x + 13, 40); }
            g.FillRectangle(new SolidBrush(OUT), 4, 0, 120, 2);
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/platform_under.png");
        }

        // --- stone wall (9-slice: L14 R14 T28), 128 = 1 unit ---
        using (var b = NewBmp(128, 128))
        {
            var g = G(b);
            g.FillRectangle(new SolidBrush(STONE), 0, 0, 128, 128);
            // bricks, rows of 32 px so the tile repeats vertically
            for (int row = 0; row < 4; row++)
            {
                float y = row * 32;
                float off = row % 2 == 0 ? 0 : 32;
                for (float x = -64 + off; x < 128; x += 64)
                {
                    var br = RRect(x + 3, y + 3, 58, 26, 7);
                    Fill(g, br, STONE_L);
                    Shade(g, br, RRect(x, y + 18, 64, 20, 0), STONE);
                    using (var pen = new Pen(STONE_D, 3)) g.DrawPath(pen, br);
                }
            }
            // mossy cap on top (top border)
            Fill(g, RRect(0, 0, 128, 26, 0), STONE_D);
            Fill(g, RRect(0, 0, 128, 20, 0), GRASS);
            for (int x = 0; x < 128; x += 16) Fill(g, Ell(x + 8, 20, 8, 6), GRASS);
            g.FillRectangle(new SolidBrush(GRASS_L), 0, 2, 128, 5);
            g.FillRectangle(new SolidBrush(OUT), 0, 0, 128, 3);
            g.FillRectangle(new SolidBrush(OUT), 0, 0, 5, 128);
            g.FillRectangle(new SolidBrush(OUT), 123, 0, 5, 128);
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/wall.png");
        }

        // --- exit: a carrot-house door. Drawn at 128x384 (1x3 units) and squeezed to 128x128,
        //     because the Exit object is scaled (1,3) and its open animation scales it ---
        using (var big = NewBmp(128, 384))
        {
            var g = G(big);
            // light colours so the red/green gate tint reads well
            var frame = RRect(6, 40, 116, 340, 54);
            Shape(g, frame, H("#F4EBDD"), 5);
            var door = RRect(22, 70, 84, 306, 40);
            Shape(g, door, H("#FFFFFF"), 4);
            for (int i = 1; i < 4; i++) Line(g, H("#D9CCBA"), 4, 22 + i * 21, 90, 22 + i * 21, 370);
            Fill(g, Ell(88, 230, 7, 7), H("#C9B9A3"));
            // carrot sign on top
            Shape(g, Ell(54, 16, 9, 7, -30), H("#E8F5E0"), 3); Shape(g, Ell(74, 16, 9, 7, 30), H("#E8F5E0"), 3);
            var carrot = Poly(42, 22, 86, 22, 64, 66);
            Shape(g, carrot, H("#FFD9BC"), 4);
            g.Dispose();
            using (var b = NewBmp(128, 128))
            {
                var g2 = G(b);
                g2.DrawImage(big, new Rectangle(0, 0, 128, 128));
                g2.Dispose(); Save(new Bitmap(b), "Art/Visual/exit_door.png");
            }
        }
    }

    static void Hills(string rel, int w, int h, int baseY, int[] periods, float[] amps, Color fill, Color light, bool trees, int seed)
    {
        using (var b = NewBmp(w, h))
        {
            var g = G(b);
            var rnd = new Random(seed);
            float[] ph = new float[periods.Length];
            for (int i = 0; i < ph.Length; i++) ph[i] = (float)rnd.NextDouble() * 6.28f;
            Func<float, float> Y = x =>
            {
                float y = baseY;
                for (int i = 0; i < periods.Length; i++) y -= amps[i] * (float)Math.Sin(x / w * Math.PI * 2 * periods[i] + ph[i]);
                return y;
            };
            if (trees)
            {
                // round tree tops behind the hill line, wrapped
                for (int i = 0; i < 16; i++)
                {
                    float x = rnd.Next(0, w);
                    float r = rnd.Next(22, 40);
                    for (int dx = -w; dx <= w; dx += w)
                    {
                        float cx = x + dx, cy = Y(x) - r * 0.6f;
                        Fill(g, RRect(cx - 4, cy, 8, r + 20, 3), H("#7D6A57"));
                        Fill(g, Ell(cx, cy, r, r), HILL_MID_D);
                        Fill(g, Ell(cx - r * 0.25f, cy - r * 0.25f, r * 0.6f, r * 0.55f), Mix(HILL_MID_D, light, 0.45f));
                    }
                }
            }
            var pts = new List<PointF>();
            for (int x = 0; x <= w; x += 4) pts.Add(new PointF(x, Y(x)));
            pts.Add(new PointF(w, h)); pts.Add(new PointF(0, h));
            var hill = new GraphicsPath(); hill.AddPolygon(pts.ToArray());
            Fill(g, hill, fill);
            // soft light on the hill tops
            var top = new List<PointF>();
            for (int x = 0; x <= w; x += 4) top.Add(new PointF(x, Y(x)));
            for (int x = w; x >= 0; x -= 4) top.Add(new PointF(x, Y(x) + 14));
            var band = new GraphicsPath(); band.AddPolygon(top.ToArray());
            Fill(g, band, A(light, 160));
            if (trees)
            {
                // little bushes and flowers on the near hill
                for (int i = 0; i < 26; i++)
                {
                    float x = rnd.Next(0, w);
                    for (int dx = -w; dx <= w; dx += w)
                    {
                        float cx = x + dx, cy = Y(x) + rnd.Next(30, 120);
                        if (cy > h - 6) continue;
                        Fill(g, Ell(cx, cy, 14, 8), A(HILL_MID_D, 200));
                    }
                }
            }
            g.Dispose(); Save(new Bitmap(b), rel);
        }
    }

    // ================= DECOR (no colliders, behind gameplay) =================
    static void Decor()
    {
        // tree: round crown, 256x320 px (PPU 100 -> 2.56 x 3.2 units)
        for (int k = 0; k < 2; k++)
        {
            using (var b = NewBmp(256, 320))
            {
                var g = G(b);
                Color leaf = k == 0 ? H("#5DB548") : H("#4FA65A"), leafL = k == 0 ? H("#8AD565") : H("#7CCB78"), leafD = k == 0 ? H("#3F8F38") : H("#38844A");
                var trunk = Poly(112, 316, 144, 316, 138, 170, 118, 170);
                Shape(g, trunk, H("#9A6A45"), 4);
                Shade(g, trunk, RRect(130, 150, 30, 180, 0), H("#7E5434"));
                Line(g, H("#7E5434"), 4, 128, 230, 150, 200);
                var crown = new GraphicsPath(FillMode.Winding);
                if (k == 0)
                {
                    crown.AddEllipse(38, 60, 120, 110); crown.AddEllipse(100, 30, 120, 120); crown.AddEllipse(60, 100, 150, 100); crown.AddEllipse(20, 110, 90, 80); crown.AddEllipse(150, 100, 90, 85);
                }
                else
                {
                    crown.AddEllipse(58, 20, 140, 140); crown.AddEllipse(30, 90, 120, 100); crown.AddEllipse(110, 90, 120, 100);
                }
                var reg = new Region(crown);
                using (var pen = new Pen(OUT, 8) { LineJoin = LineJoin.Round })
                {
                    var outline = new GraphicsPath(); outline.AddPath(crown, false);
                    // draw outline by filling region dilated: draw each ellipse outline then fill region
                    g.DrawPath(pen, crown);
                }
                using (var br = new SolidBrush(leaf)) g.FillRegion(br, reg);
                var st = g.Save(); g.SetClip(reg, CombineMode.Replace);
                Fill(g, Ell(150, 200, 130, 60), leafD);
                Fill(g, Ell(100, 70, 60, 40), leafL);
                Fill(g, Ell(170, 60, 30, 20), leafL);
                // leaf dots
                var rnd = new Random(3 + k);
                for (int i = 0; i < 14; i++) Fill(g, Ell(rnd.Next(40, 220), rnd.Next(40, 200), 6, 4, rnd.Next(0, 180)), A(leafD, 160));
                g.Restore(st);
                if (k == 1) { Fill(g, Ell(90, 110, 7, 7), H("#E8463C")); Fill(g, Ell(160, 80, 7, 7), H("#E8463C")); Fill(g, Ell(130, 150, 7, 7), H("#E8463C")); }
                g.Dispose(); Save(new Bitmap(b), "Art/Visual/Decor/tree" + k + ".png");
            }
        }

        // bush 192x112
        using (var b = NewBmp(192, 112))
        {
            var g = G(b);
            var crown = new GraphicsPath(FillMode.Winding);
            crown.AddEllipse(10, 40, 80, 70); crown.AddEllipse(50, 14, 90, 90); crown.AddEllipse(100, 36, 82, 74);
            using (var pen = new Pen(OUT, 7)) g.DrawPath(pen, crown);
            var reg = new Region(crown);
            using (var br = new SolidBrush(GRASS)) g.FillRegion(br, reg);
            var st = g.Save(); g.SetClip(reg, CombineMode.Replace);
            Fill(g, Ell(110, 110, 100, 30), GRASS_D);
            Fill(g, Ell(80, 40, 30, 18), GRASS_L); Fill(g, Ell(140, 56, 18, 12), GRASS_L);
            g.Restore(st);
            Fill(g, Ell(60, 70, 6, 6), H("#FF8FB1")); Fill(g, Ell(120, 44, 6, 6), H("#FFFFFF")); Fill(g, Ell(150, 80, 6, 6), H("#FFD54A"));
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/Decor/bush.png");
        }

        // flowers patch 128x96
        using (var b = NewBmp(128, 96))
        {
            var g = G(b);
            Color[] petals = { H("#FF8FB1"), H("#FFFFFF"), H("#FFD54A"), H("#B89CFF") };
            var rnd = new Random(4);
            for (int i = 0; i < 6; i++)
            {
                float x = 14 + i * 20 + rnd.Next(-4, 4), top = 30 + rnd.Next(0, 30);
                Line(g, GRASS_D, 4, x, 96, x + rnd.Next(-4, 4), top);
                Fill(g, Ell(x - 6, 80, 8, 4, -30), GRASS);
                Color pc = petals[i % petals.Length];
                for (int p = 0; p < 5; p++)
                {
                    float a = p * 72 * (float)Math.PI / 180f;
                    var pet = Ell(x + (float)Math.Cos(a) * 7, top + (float)Math.Sin(a) * 7, 6, 6);
                    Shape(g, pet, pc, 1.5f);
                }
                Fill(g, Ell(x, top, 4.5f, 4.5f), H("#FFB02E"));
            }
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/Decor/flowers.png");
        }

        // grass tuft 96x64
        using (var b = NewBmp(96, 64))
        {
            var g = G(b);
            var t = Poly(10, 64, 20, 20, 30, 56, 40, 6, 50, 56, 62, 16, 70, 58, 86, 26, 86, 64);
            Shape(g, t, GRASS, 2.5f);
            Shade(g, t, RRect(0, 46, 96, 30, 0), GRASS_D);
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/Decor/tuft.png");
        }

        // mushroom 96x96
        using (var b = NewBmp(96, 96))
        {
            var g = G(b);
            Shape(g, RRect(38, 44, 22, 48, 9), H("#FFF3E0"), 3);
            var cap = new GraphicsPath(); cap.AddPie(10, 10, 76, 70, 180, 180); cap.CloseFigure();
            Shape(g, cap, H("#E84A4A"), 3);
            Fill(g, Ell(30, 32, 7, 6), WHITE); Fill(g, Ell(58, 26, 9, 7), WHITE); Fill(g, Ell(70, 40, 5, 4), WHITE);
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/Decor/mushroom.png");
        }

        // stone 128x80
        using (var b = NewBmp(128, 80))
        {
            var g = G(b);
            var s = Blob(new[] { new PointF(10, 76), new PointF(18, 40), new PointF(50, 16), new PointF(92, 20), new PointF(118, 50), new PointF(120, 76) }, 0.4f);
            Shape(g, s, STONE, 3);
            Shade(g, s, Ell(90, 80, 70, 30), STONE_D);
            Fill(g, Ell(50, 34, 16, 8, -20), STONE_L);
            Fill(g, Ell(30, 70, 16, 6), A(GRASS, 230)); Fill(g, Ell(100, 72, 18, 6), A(GRASS, 230));
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/Decor/stone.png");
        }

        // fence 192x96 (two posts and rails)
        using (var b = NewBmp(192, 96))
        {
            var g = G(b);
            Shape(g, RRect(4, 30, 184, 14, 6), WOOD, 3);
            Shape(g, RRect(4, 58, 184, 14, 6), WOOD, 3);
            foreach (float x in new[] { 18f, 96f, 174f })
            {
                var post = Poly(x - 10, 96, x - 10, 16, x, 4, x + 10, 16, x + 10, 96);
                Shape(g, post, WOOD_L, 3);
                Shade(g, post, RRect(x + 2, 0, 12, 96, 0), WOOD);
            }
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/Decor/fence.png");
        }
    }

    // ================= RABBIT (player) =================
    // Cell 128x128, pivot centre. Feet at y=114 (0.5 unit below the centre = bottom of the 1x1 collider).
    class RPose { public float bob, ear1 = -8, ear2 = 10, lf, lfLift, rf, rfLift, arm = 20, scarf; public bool blink, jump; }

    static void Rabbit()
    {
        // idle 4f: breathe, ears wiggle, frame 3 blinks (as before)
        Sheet("Sprites/player_idle_4f.png", 128, 128, 4, i =>
        {
            var p = new RPose();
            p.bob = new[] { 0f, 2f, 0f, -1f }[i];
            p.ear1 = -8 + new[] { 0f, -3f, 0f, 2f }[i];
            p.ear2 = 10 + new[] { 0f, 4f, 2f, -2f }[i];
            p.scarf = new[] { 0f, 2f, 4f, 2f }[i];
            p.blink = i == 3;
            return p;
        }, DrawRabbit);
        // walk 4f: hop cycle
        Sheet("Sprites/player_walk_4f.png", 128, 128, 4, i =>
        {
            var p = new RPose();
            p.bob = new[] { 0f, -5f, 0f, -5f }[i];
            p.lf = new[] { 10f, 2f, -10f, 2f }[i]; p.lfLift = new[] { 0f, 5f, 0f, 0f }[i];
            p.rf = new[] { -10f, 2f, 10f, 2f }[i]; p.rfLift = new[] { 0f, 0f, 0f, 5f }[i];
            p.ear1 = -14 + new[] { 0f, -6f, 0f, -6f }[i]; p.ear2 = 4 + new[] { 0f, -6f, 0f, -6f }[i];
            p.arm = new[] { -10f, 20f, 50f, 20f }[i];
            p.scarf = new[] { 2f, 6f, 2f, 6f }[i];
            return p;
        }, DrawRabbit);
        // jump 1f
        Sheet("Sprites/player_jump_1f.png", 128, 128, 1, i =>
        {
            var p = new RPose { jump = true, bob = -4, ear1 = -34, ear2 = -20, lf = 12, lfLift = 4, rf = -14, rfLift = 10, arm = -50, scarf = 8 };
            return p;
        }, DrawRabbit);
    }

    static void DrawRabbit(Graphics g, float W, float Hh, RPose p)
    {
        // feet at y=126, scaled 1.28 around the feet: head top lands 1.33 units above the feet at PPU 68
        var st0 = g.Save();
        g.TranslateTransform(64, 126); g.ScaleTransform(1.28f, 1.28f);
        DrawRabbitBody(g, p);
        g.Restore(st0);
    }

    static void DrawRabbitBody(Graphics g, RPose p)
    {
        float cx = -2, fy = 0, b = p.bob;
        float ow = 2.6f;
        float headX = cx + 6, headY = fy - 50 + b;
        // scarf tail (behind)
        var tail = Blob(new[] { new PointF(cx - 6, fy - 37 + b), new PointF(cx - 30, fy - 40 + b - p.scarf), new PointF(cx - 42, fy - 34 + b - p.scarf * 1.5f), new PointF(cx - 30, fy - 30 + b - p.scarf * 0.5f), new PointF(cx - 8, fy - 31 + b) }, 0.4f);
        Shape(g, tail, SCARF_D, ow);
        // back ear
        DrawEar(g, headX - 8, headY - 16, p.ear1, 23, ow, true);
        // back foot
        Shape(g, Ell(cx - 6 + p.rf, fy - 5 - p.rfLift, 12, 6), CREAM_SH, ow);
        // tail puff
        Shape(g, Ell(cx - 22, fy - 22 + b, 9, 9), WHITE, ow);
        // body
        var body = Ell(cx, fy - 22 + b, 20, 19);
        Shape(g, body, WHITE, ow);
        Shade(g, body, Ell(cx - 8, fy - 8 + b, 26, 12), CREAM_SH);
        Fill(g, Ell(cx + 6, fy - 20 + b, 10, 11), H("#FFFFFF"));
        // front foot
        Shape(g, Ell(cx + 8 + p.lf, fy - 5 - p.lfLift, 13, 6.5f), WHITE, ow);
        // head
        var head = Ell(headX, headY, 23, 20);
        Shape(g, head, WHITE, ow);
        Shade(g, head, Ell(headX - 10, headY + 16, 26, 10), CREAM_SH);
        // front ear
        DrawEar(g, headX + 4, headY - 16, p.ear2, 25, ow, false);
        // scarf band
        var band = RRect(cx - 16, fy - 39 + b, 34, 9, 4.5f);
        Shape(g, band, SCARF, ow * 0.8f);
        Fill(g, RRect(cx - 14, fy - 34 + b, 30, 3, 1.5f), SCARF_D);
        // arm
        float ax = cx + 10, ay = fy - 30 + b;
        float ar = Rad(p.arm);
        Shape(g, Ell(ax + (float)Math.Sin(ar) * 6, ay + (float)Math.Cos(ar) * 6, 5.5f, 8.5f, -p.arm), WHITE, ow * 0.8f);
        // face: muzzle, nose, eye, blush
        Fill(g, Ell(headX + 15, headY + 6, 9, 7), H("#FFFFFF"));
        Shape(g, Ell(headX + 22, headY + 1, 3.8f, 3f), PINK_D, 1.2f);
        Arc(g, OUT, 1.8f, headX + 18, headY + 8, 3, 3, 10, 150);
        Fill(g, Ell(headX + 8, headY + 8, 5, 3), A(PINK, 170));
        if (p.blink) Arc(g, OUT, 2.6f, headX + 9, headY - 3, 4.5f, 3, 10, 160);
        else
        {
            Fill(g, Ell(headX + 9, headY - 4, 4.6f, 6.4f), OUT);
            Fill(g, Ell(headX + 10.5f, headY - 6.5f, 1.8f, 2.2f), H("#FFFFFF"));
        }
        if (p.jump) Arc(g, OUT, 1.6f, headX + 18, headY + 9, 2.5f, 2f, 0, 360);
    }

    static void DrawEar(Graphics g, float bx, float by, float deg, float len, float ow, bool back)
    {
        float r = Rad(deg);
        float cx = bx + (float)Math.Sin(r) * len * 0.5f, cy = by - (float)Math.Cos(r) * len * 0.5f;
        var ear = Ell(cx, cy, 7.5f, len * 0.66f, deg);
        Shape(g, ear, back ? CREAM_SH : WHITE, ow);
        Fill(g, Ell(cx + (float)Math.Sin(r) * 2, cy - (float)Math.Cos(r) * 2, 3.6f, len * 0.45f, deg), back ? PINK_D : PINK);
    }

    static void Sheet<TPose>(string rel, int cw, int ch, int n, Func<int, TPose> pose, Action<Graphics, float, float, TPose> draw)
    {
        using (var b = NewBmp(cw * n, ch))
        {
            var g = G(b);
            for (int i = 0; i < n; i++)
            {
                var st = g.Save();
                g.SetClip(new Rectangle(i * cw, 0, cw, ch));
                g.TranslateTransform(i * cw, 0);
                draw(g, cw, ch, pose(i));
                g.Restore(st);
            }
            g.Dispose();
            Save(new Bitmap(b), rel);
        }
    }

    // ================= WOLF (enemies) =================
    // Frames are 200 px tall, pivot bottom-centre, sprite faces right.
    class WPose { public float bob, lean, crouch, legA, legB, liftA, liftB, arm1 = 30, arm2 = -20, tail; public bool mouth, swoosh; public float swooshT; }

    static void Wolf()
    {
        Sheet("Sprites/samurai_idle_6f.png", 112, 200, 6, i => new WPose { bob = (float)Math.Sin(i / 6f * Math.PI * 2) * 2, tail = (float)Math.Sin(i / 6f * Math.PI * 2) * 6 }, (g, w, h, p) => DrawWolf(g, w, h, p));
        Sheet("Sprites/samurai_walk_8f.png", 120, 200, 8, i =>
        {
            float t = i / 8f * (float)Math.PI * 2;
            return new WPose { bob = -Math.Abs((float)Math.Sin(t)) * 4, legA = (float)Math.Sin(t) * 12, legB = -(float)Math.Sin(t) * 12, liftA = Math.Max(0, (float)Math.Cos(t)) * 6, liftB = Math.Max(0, -(float)Math.Cos(t)) * 6, arm1 = 30 - (float)Math.Sin(t) * 25, arm2 = -20 + (float)Math.Sin(t) * 25, tail = (float)Math.Sin(t) * 8 };
        }, (g, w, h, p) => DrawWolf(g, w, h, p));
        Sheet("Sprites/samurai_run_8f.png", 120, 200, 8, i =>
        {
            float t = i / 8f * (float)Math.PI * 2;
            return new WPose { lean = 10, bob = -Math.Abs((float)Math.Sin(t)) * 7, legA = (float)Math.Sin(t) * 20, legB = -(float)Math.Sin(t) * 20, liftA = Math.Max(0, (float)Math.Cos(t)) * 12, liftB = Math.Max(0, -(float)Math.Cos(t)) * 12, arm1 = 60 - (float)Math.Sin(t) * 40, arm2 = -30 + (float)Math.Sin(t) * 40, tail = 20 + (float)Math.Sin(t) * 8, mouth = true };
        }, (g, w, h, p) => DrawWolf(g, w, h, p));
        Sheet("Sprites/samurai_stance_6f.png", 176, 200, 6, i => new WPose { crouch = 10 + (float)Math.Sin(i / 6f * Math.PI * 2) * 2, lean = 6, legA = 14, legB = -14, arm1 = 120, arm2 = 100, mouth = true, tail = 25 + i % 2 * 4 }, (g, w, h, p) => DrawWolf(g, w, h, p));
        Sheet("Sprites/samurai_attack_5f.png", 204, 200, 5, i =>
        {
            float[] arm = { 150f, 120f, 70f, 40f, 30f };
            return new WPose { lean = new[] { 0f, 8f, 16f, 14f, 6f }[i], crouch = new[] { 6f, 4f, 0f, 0f, 2f }[i], legA = 18, legB = -12, arm1 = arm[i], arm2 = -10, mouth = true, swoosh = i == 2 || i == 3, swooshT = i == 2 ? 0.6f : 1f, tail = 20 };
        }, (g, w, h, p) => DrawWolf(g, w, h, p));
    }

    static void DrawWolf(Graphics g, float W, float Hh, WPose p)
    {
        float cx = W / 2f, fy = 197, ow = 3.2f;
        float b = p.bob + p.crouch;
        var st = g.Save();
        // lean: rotate the upper body around the hips
        float hipX = cx - 2, hipY = fy - 46 + b;
        // tail
        float td = -50 - p.tail, tr = Rad(td);
        float tcx = cx - 30, tcy = fy - 62 + b;
        var tail = Ell(tcx, tcy, 11, 28, td);
        Shape(g, tail, WOLF, ow);
        // light tip, clipped to the tail
        Shade(g, tail, Ell(tcx + 26 * (float)Math.Sin(tr), tcy - 26 * (float)Math.Cos(tr), 12, 12), WOLF_L);
        // back leg
        DrawLeg(g, hipX - 6, hipY, p.legB, p.liftB, fy, WOLF_D, ow);
        // back arm
        DrawArm(g, cx - 4 + p.lean * 0.6f, fy - 92 + b, p.arm2, WOLF_D, ow, false);
        g.TranslateTransform(hipX, hipY); g.RotateTransform(p.lean); g.TranslateTransform(-hipX, -hipY);
        // torso
        var torso = Ell(cx - 2, fy - 72 + b, 24, 34);
        Shape(g, torso, WOLF, ow);
        Shade(g, torso, Ell(cx - 22, fy - 72 + b, 16, 40), WOLF_D);
        Fill(g, Ell(cx + 6, fy - 64 + b, 12, 22), WOLF_L);
        g.Restore(st);
        st = g.Save();
        // front leg
        DrawLeg(g, hipX + 8, hipY, p.legA, p.liftA, fy, WOLF, ow);
        g.TranslateTransform(hipX, hipY); g.RotateTransform(p.lean); g.TranslateTransform(-hipX, -hipY);
        // head
        float hx = cx + 4, hy = fy - 118 + b;
        // ears
        var e1 = Poly(hx - 20, hy - 10, hx - 16, hy - 42, hx - 2, hy - 18);
        Shape(g, e1, WOLF_D, ow);
        var e2 = Poly(hx - 4, hy - 16, hx + 6, hy - 46, hx + 16, hy - 14);
        Shape(g, e2, WOLF, ow);
        Fill(g, Poly(hx + 1, hy - 18, hx + 6, hy - 37, hx + 11, hy - 17), PINK_D);
        // bandana
        var band = Poly(cx - 22, fy - 100 + b, cx + 22, fy - 100 + b, cx + 16, fy - 88 + b, cx - 4, fy - 82 + b, cx - 20, fy - 88 + b);
        Shape(g, band, BAND, ow);
        Fill(g, Poly(cx - 4, fy - 84 + b, cx - 12, fy - 70 + b, cx + 2, fy - 76 + b), BAND_D);
        // head shape + snout
        var head = Ell(hx, hy, 26, 22);
        Shape(g, head, WOLF, ow);
        Shade(g, head, Ell(hx - 18, hy + 6, 18, 20), WOLF_D);
        var snout = Blob(new[] { new PointF(hx + 6, hy - 6), new PointF(hx + 34, hy - 4), new PointF(hx + 44, hy + 4), new PointF(hx + 34, hy + 13), new PointF(hx + 8, hy + 14) }, 0.45f);
        Shape(g, snout, WOLF_L, ow);
        Fill(g, Ell(hx - 8, hy + 10, 10, 6), WOLF_L);
        Shape(g, Ell(hx + 43, hy, 5.5f, 4.5f), OUT, 0);
        if (p.mouth)
        {
            Fill(g, Poly(hx + 14, hy + 9, hx + 40, hy + 7, hx + 36, hy + 16, hx + 16, hy + 17), H("#7A2534"));
            Fill(g, Poly(hx + 20, hy + 9, hx + 23, hy + 15, hx + 26, hy + 9), WHITE);
            Fill(g, Poly(hx + 31, hy + 8, hx + 33, hy + 13, hx + 35, hy + 8), WHITE);
        }
        else
        {
            Line(g, OUT, 2.4f, hx + 18, hy + 10, hx + 36, hy + 9);
            Fill(g, Poly(hx + 24, hy + 10, hx + 27, hy + 16, hx + 30, hy + 10), WHITE);
        }
        // angry eye
        Fill(g, Ell(hx + 10, hy - 4, 7.5f, 6.5f), H("#FFFDF0"));
        Fill(g, Ell(hx + 12, hy - 3, 4.2f, 4.6f), H("#E8323C"));
        Fill(g, Ell(hx + 12.5f, hy - 3, 2f, 2.6f), OUT);
        Fill(g, Ell(hx + 11, hy - 5, 1.2f, 1.2f), H("#FFFFFF"));
        Line(g, OUT, 3.6f, hx + 1, hy - 14, hx + 19, hy - 8);
        // front arm with claws
        DrawArm(g, cx + 6, fy - 88 + b, p.arm1, WOLF, ow, true);
        g.Restore(st);
        if (p.swoosh)
        {
            // claw swipe arc in front of the wolf
            float sx = cx + 40, sy = fy - 80;
            for (int k = 0; k < 3; k++)
                Arc(g, A(H("#FFFFFF"), (int)(220 * p.swooshT) - k * 50), 6 - k * 1.5f, sx - 6 + k * 6, sy, 52, 42, -70, 130 * p.swooshT);
        }
    }

    static void DrawLeg(Graphics g, float hx, float hy, float swing, float lift, float fy, Color c, float ow)
    {
        float fx = hx + swing, footY = fy - 6 - lift;
        var leg = Poly(hx - 9, hy - 6, hx + 9, hy - 6, fx + 7, footY - 4, fx - 7, footY - 4);
        Shape(g, leg, c, ow);
        Shape(g, Ell(fx + 6, footY, 14, 7), c, ow);
        Fill(g, Ell(fx + 14, footY + 1, 4, 3), WOLF_DD);
    }

    static void DrawArm(Graphics g, float sx, float sy, float deg, Color c, float ow, bool claws)
    {
        float r = Rad(deg);
        float ex = sx + (float)Math.Sin(r) * 34, ey = sy + (float)Math.Cos(r) * 34;
        var arm = new GraphicsPath();
        float nx = (float)Math.Cos(r) * 7, ny = -(float)Math.Sin(r) * 7;
        arm.AddPolygon(new[] { new PointF(sx - nx, sy - ny), new PointF(sx + nx, sy + ny), new PointF(ex + nx * 0.8f, ey + ny * 0.8f), new PointF(ex - nx * 0.8f, ey - ny * 0.8f) });
        Shape(g, arm, c, ow);
        Shape(g, Ell(sx, sy, 9, 9), c, 0);
        Shape(g, Ell(ex, ey, 8.5f, 8.5f), c, ow);
        if (claws)
            for (int k = -1; k <= 1; k++)
            {
                float a = r + k * 0.4f;
                float tx = ex + (float)Math.Sin(a) * 13, ty = ey + (float)Math.Cos(a) * 13;
                Line(g, WHITE, 3, ex + (float)Math.Sin(a) * 6, ey + (float)Math.Cos(a) * 6, tx, ty);
            }
    }

    // ================= BOSS: the Wolf King =================
    static void Boss()
    {
        using (var big = NewBmp(256, 256))
        {
            var g = G(big);
            // faces left (it shoots to the left): draw the wolf facing right, then mirror
            g.TranslateTransform(256, 0); g.ScaleTransform(-1, 1);
            // cape
            var cape = Blob(new[] { new PointF(80, 70), new PointF(40, 150), new PointF(30, 246), new PointF(150, 248), new PointF(150, 120) }, 0.4f);
            Shape(g, cape, H("#6E3FA8"), 5);
            Fill(g, Ell(70, 230, 40, 14), H("#58308A"));
            g.TranslateTransform(128 - 100 * 1.25f / 2f + 10, 256 - 200 * 1.25f + 2);
            g.ScaleTransform(1.25f, 1.25f);
            DrawWolf(g, 100, 200, new WPose { arm1 = 80, arm2 = -20, mouth = true, crouch = 0, legA = 12, legB = -10, tail = 10 });
            // crown
            float hx = 54, hy = 197 - 118 - 40;
            var crown = Poly(hx - 22, hy + 8, hx - 24, hy - 14, hx - 12, hy - 2, hx - 2, hy - 20, hx + 8, hy - 2, hx + 20, hy - 14, hx + 18, hy + 8);
            Shape(g, crown, GOLD, 3);
            Fill(g, Ell(hx - 2, hy, 4, 4), H("#E8323C"));
            Fill(g, RRect(hx - 21, hy + 2, 38, 5, 2), GOLD_D);
            g.Dispose();
            Save(new Bitmap(big), "Art/Visual/boss.png");
        }
    }

    // ================= ITEMS =================
    static void Items()
    {
        // coin 6f spin (128 cells, centre pivot): gold coin with a carrot emblem
        float[] wid = { 1f, 0.72f, 0.3f, 0.09f, 0.3f, 0.72f };
        Sheet("Sprites/coin_spin_6f.png", 128, 128, 6, i => wid[i], (g, w, h, k) =>
        {
            float rx = 46 * k + 4, ry = 50;
            var coin = Ell(64, 64, rx, ry);
            Shape(g, coin, GOLD_D, 4);
            var face = Ell(64 - rx * 0.06f, 64, rx * 0.86f, ry * 0.86f);
            Fill(g, face, GOLD);
            Shade(g, face, Ell(64 + rx * 0.4f, 90, rx, 30), Mix(GOLD, GOLD_D, 0.35f));
            if (k > 0.5f)
            {
                var st = g.Save(); g.TranslateTransform(64, 64); g.ScaleTransform(k, 1);
                var carrot = Poly(-10, -14, 10, -14, 0, 24);
                Fill(g, carrot, GOLD_D);
                Fill(g, Ell(-5, -20, 4, 8, -25), GOLD_D); Fill(g, Ell(5, -20, 4, 8, 25), GOLD_D);
                g.Restore(st);
                Fill(g, Ell(64 - rx * 0.45f, 36, rx * 0.16f, 12, 20), GOLD_L);
            }
            else if (k > 0.2f) Fill(g, Ell(64 - rx * 0.3f, 40, rx * 0.2f, 12), GOLD_L);
        });

        // fire 6f (128 cells, pivot bottom): layered flame with outline
        Sheet("Sprites/fire_6f.png", 128, 128, 6, i => i, (g, w, h, i) =>
        {
            float t = i / 6f * (float)Math.PI * 2;
            float sway = (float)Math.Sin(t) * 6, grow = (float)Math.Sin(t * 2) * 5;
            Func<float, float, float, GraphicsPath> flame = (scale, dx, dy) => Blob(new[] {
                new PointF(64 + dx - 34 * scale, 124 + dy), new PointF(64 + dx - 38 * scale, 96 + dy), new PointF(64 + dx - 20 * scale + sway * 0.5f, 60 + dy - grow * scale),
                new PointF(64 + dx + sway, (24 + dy) + (1 - scale) * 70 - grow), new PointF(64 + dx + 20 * scale + sway * 0.5f, 66 + dy), new PointF(64 + dx + 38 * scale, 98 + dy), new PointF(64 + dx + 34 * scale, 124 + dy) }, 0.5f);
            Shape(g, flame(1f, 0, 0), H("#F2552C"), 3.5f);
            Fill(g, flame(0.72f, 0, 2), H("#FF9A2E"));
            Fill(g, flame(0.45f, 0, 4), H("#FFD84A"));
            Fill(g, Ell(64, 112, 14, 10), H("#FFF6C8"));
            // embers
            Fill(g, Ell(30 + i * 9 % 60, 30 + i * 13 % 40, 3, 3), H("#FFD84A"));
        });

        // heart pickup (1 unit at PPU 128)
        using (var b = NewBmp(128, 128))
        {
            var g = G(b);
            var heart = new GraphicsPath();
            heart.AddBezier(64, 112, 4, 70, 14, 10, 64, 38);
            heart.AddBezier(64, 38, 114, 10, 124, 70, 64, 112);
            heart.CloseFigure();
            Shape(g, heart, H("#F2445A"), 4);
            Shade(g, heart, Ell(90, 100, 50, 40), H("#C92B44"));
            Fill(g, Ell(42, 42, 10, 7, -35), H("#FFC2CB"));
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/heart.png");
        }

        // falling rock (1 unit, matches its 1-unit collider)
        using (var b = NewBmp(128, 128))
        {
            var g = G(b);
            var rock = Blob(new[] { new PointF(20, 70), new PointF(34, 24), new PointF(76, 12), new PointF(112, 42), new PointF(110, 92), new PointF(70, 116), new PointF(30, 104) }, 0.35f);
            Shape(g, rock, STONE, 4);
            Shade(g, rock, Ell(96, 110, 70, 44), STONE_D);
            Fill(g, Ell(56, 40, 18, 10, -20), STONE_L);
            Line(g, STONE_D, 3, 70, 60, 88, 76); Line(g, STONE_D, 3, 88, 76, 84, 92);
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/rock.png");
        }

        // bomb (1 unit)
        using (var b = NewBmp(128, 128))
        {
            var g = G(b);
            var body = Ell(60, 72, 44, 44);
            Shape(g, body, H("#3E3A52"), 4);
            Shade(g, body, Ell(84, 100, 46, 34), H("#2B2838"));
            Fill(g, Ell(44, 54, 12, 8, -40), H("#7C7896"));
            Shape(g, RRect(70, 22, 22, 16, 4), H("#7C7896"), 3);
            using (var pen = new Pen(H("#A27C55"), 5) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, 82, 22, 90, 8, 104, 16, 108, 8);
            Fill(g, Ell(110, 8, 9, 9), H("#FFD84A")); Fill(g, Ell(110, 8, 4.5f, 4.5f), WHITE);
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/bomb.png");
        }

        // player shot: a round carrot slice with a leaf (symmetric, flies both ways)
        using (var b = NewBmp(128, 128))
        {
            var g = G(b);
            Fill(g, Ell(64, 68, 58, 56), A(H("#FFC48A"), 80));
            Shape(g, Ell(64, 70, 40, 40), CARROT, 4);
            Fill(g, Ell(64, 70, 26, 26), H("#FFA552"));
            Fill(g, Ell(64, 70, 10, 10), H("#FFC47A"));
            Shape(g, Ell(54, 26, 8, 14, -25), LEAF, 3); Shape(g, Ell(74, 26, 8, 14, 25), LEAF, 3);
            Fill(g, Ell(52, 56, 9, 6, -30), H("#FFE0B8"));
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/shot_carrot.png");
        }

        // enemy shot: purple energy orb
        using (var b = NewBmp(128, 128))
        {
            var g = G(b);
            Fill(g, Ell(64, 64, 60, 60), A(H("#B48CFF"), 70));
            Shape(g, Ell(64, 64, 42, 42), H("#8E5BEA"), 4);
            Fill(g, Ell(64, 64, 26, 26), H("#C9A8FF"));
            Fill(g, Ell(54, 52, 10, 8), WHITE);
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/shot_enemy.png");
        }

        // boss fireball
        using (var b = NewBmp(128, 128))
        {
            var g = G(b);
            Fill(g, Ell(64, 64, 62, 62), A(H("#FFB347"), 80));
            Shape(g, Ell(64, 64, 44, 44), H("#F2552C"), 4);
            Fill(g, Ell(66, 62, 30, 30), H("#FF9A2E"));
            Fill(g, Ell(68, 60, 16, 16), H("#FFE37A"));
            g.Dispose(); Save(new Bitmap(b), "Art/Visual/fireball.png");
        }
    }
}
