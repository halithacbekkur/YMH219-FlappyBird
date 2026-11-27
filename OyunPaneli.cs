using System.Drawing.Drawing2D;

namespace YMH219_FlappyBird;

/// <summary>Oyunu GDI+ ile çizen, çift tamponlu panel. Oyun mantığına yalnızca okuma amaçlı erişir.</summary>
public class OyunPaneli : Control
{
    private readonly Oyun _oyun;
    private double _zeminOfset;
    private double _bulutOfset;
    private double _kanatFazi;

    // Sabit bulut yerleşimi (x, y, ölçek)
    private static readonly (float x, float y, float olcek)[] Bulutlar =
    {
        (40, 90, 1.0f), (230, 150, 0.8f), (380, 70, 1.2f), (520, 210, 0.9f), (650, 120, 1.0f)
    };

    private static readonly FontFamily Yazi = FontFamily.Families.Any(f => f.Name == "Segoe UI Black")
        ? new FontFamily("Segoe UI Black") : new FontFamily("Segoe UI");

    public OyunPaneli(Oyun oyun)
    {
        _oyun = oyun;
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        TabStop = false;
    }

    /// <summary>Oyun alanı → piksel ölçeği (yüksek DPI ekranlarda pencere büyüyebilir).</summary>
    private float Olcek => ClientSize.Width / (float)_oyun.Genislik;

    /// <summary>Oyun Bitti kartının oyun koordinatlarındaki konumu.</summary>
    public RectangleF Kart => new((float)(_oyun.Genislik - 300) / 2, 190, 300, 270);

    /// <summary>Kartın piksel cinsinden konumu (düğmeyi yerleştirmek için).</summary>
    public Rectangle KartPiksel
    {
        get
        {
            var k = Kart; float o = Olcek;
            return Rectangle.Round(new RectangleF(k.X * o, k.Y * o, k.Width * o, k.Height * o));
        }
    }

    /// <summary>Animasyon durumunu (zemin, bulut, kanat) ilerletip yeniden çizer.</summary>
    public void Ilerle(double dt)
    {
        if (!_oyun.Duraklatildi)
        {
            double hiz = _oyun.Durum switch
            {
                OyunDurumu.Hazir => 120,
                OyunDurumu.Oynaniyor => _oyun.BoruHizi,
                _ => 0
            };
            _zeminOfset = (_zeminOfset + hiz * dt) % 28;
            _bulutOfset += 14 * dt;
            bool kanatCirpiyor = _oyun.Durum == OyunDurumu.Hazir || (_oyun.Durum == OyunDurumu.Oynaniyor && _oyun.Kus.HizY < 200);
            if (kanatCirpiyor) _kanatFazi += dt * 18;
        }
        Invalidate();
    }

    protected override void OnPaintBackground(PaintEventArgs e) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        float o = Olcek;
        g.ScaleTransform(o, o);

        GokyuzuCiz(g);
        foreach (var b in _oyun.Borular) BoruCiz(g, b);
        ZeminCiz(g);
        KusCiz(g);
        SkorCiz(g);

        switch (_oyun.Durum)
        {
            case OyunDurumu.Hazir: HazirCiz(g); break;
            case OyunDurumu.OyunBitti: OyunBittiCiz(g); break;
        }
        if (_oyun.Duraklatildi) DuraklatCiz(g);
    }

    // ----------------------------------------------------------- Arka plan

    private void GokyuzuCiz(Graphics g)
    {
        var alan = new RectangleF(0, 0, (float)_oyun.Genislik, (float)_oyun.ZeminY + 2);
        using (var f = new LinearGradientBrush(alan, Color.FromArgb(70, 185, 235), Color.FromArgb(205, 238, 250), 90f))
            g.FillRectangle(f, alan);

        // Uzak tepeler (yavaş kayar)
        float w = (float)_oyun.Genislik, zemin = (float)_oyun.ZeminY;
        var tepe = new List<PointF> { new(0, zemin) };
        for (float x = 0; x <= w + 8; x += 8)
        {
            float t = x + (float)_bulutOfset * 2;
            float y = zemin - 50 - 22 * MathF.Sin(t / 55f) - 12 * MathF.Sin(t / 23f + 1.3f);
            tepe.Add(new PointF(x, y));
        }
        tepe.Add(new PointF(w, zemin));
        using (var b = new SolidBrush(Color.FromArgb(150, 212, 178))) g.FillPolygon(b, tepe.ToArray());

        // Bulutlar
        using var bulut = new SolidBrush(Color.FromArgb(235, 255, 255, 255));
        float tur = w + 260;
        foreach (var (bx, by, s) in Bulutlar)
        {
            float x = ((bx - (float)_bulutOfset) % tur + tur) % tur - 130;
            g.FillEllipse(bulut, x, by, 70 * s, 28 * s);
            g.FillEllipse(bulut, x + 14 * s, by - 14 * s, 38 * s, 34 * s);
            g.FillEllipse(bulut, x + 36 * s, by - 8 * s, 34 * s, 30 * s);
        }
    }

    private void ZeminCiz(Graphics g)
    {
        float w = (float)_oyun.Genislik, y = (float)_oyun.ZeminY, h = (float)_oyun.ZeminYuksekligi;
        using (var kum = new SolidBrush(Color.FromArgb(224, 216, 150))) g.FillRectangle(kum, 0, y, w, h);

        // Kayan çizgili şerit
        using (var yesil = new SolidBrush(Color.FromArgb(115, 191, 46))) g.FillRectangle(yesil, 0, y, w, 16);
        using (var acik = new SolidBrush(Color.FromArgb(155, 224, 80)))
        {
            for (float x = -28 + (float)(-_zeminOfset); x < w + 28; x += 28)
            {
                var p = new[] { new PointF(x, y), new PointF(x + 14, y), new PointF(x + 2, y + 16), new PointF(x - 12, y + 16) };
                g.FillPolygon(acik, p);
            }
        }
        using (var kalem = new Pen(Color.FromArgb(84, 56, 71), 3)) g.DrawLine(kalem, 0, y, w, y);
        using (var kalem2 = new Pen(Color.FromArgb(180, 170, 110), 2)) g.DrawLine(kalem2, 0, y + 18, w, y + 18);
    }

    // ----------------------------------------------------------- Borular

    private void BoruCiz(Graphics g, Boru b)
    {
        float x = (float)b.X, w = (float)b.Genislik;
        float ust = (float)b.BoslukUst, alt = (float)b.BoslukAlt, zemin = (float)_oyun.ZeminY;
        const float kapYuk = 26, kapTasma = 5;

        // Üst boru: gövde + alt ucunda kapak
        GovdeCiz(g, new RectangleF(x, -4, w, ust + 4 - kapYuk));
        GovdeCiz(g, new RectangleF(x - kapTasma, ust - kapYuk, w + kapTasma * 2, kapYuk));
        // Alt boru: üst ucunda kapak + gövde
        GovdeCiz(g, new RectangleF(x - kapTasma, alt, w + kapTasma * 2, kapYuk));
        GovdeCiz(g, new RectangleF(x, alt + kapYuk, w, zemin - alt - kapYuk + 2));
    }

    private static void GovdeCiz(Graphics g, RectangleF r)
    {
        if (r.Height <= 0) return;
        using (var f = new LinearGradientBrush(r, Color.FromArgb(94, 175, 38), Color.FromArgb(94, 175, 38), 0f))
        {
            f.InterpolationColors = new ColorBlend
            {
                Positions = new[] { 0f, 0.3f, 0.7f, 1f },
                Colors = new[] { Color.FromArgb(92, 170, 36), Color.FromArgb(165, 232, 90), Color.FromArgb(125, 205, 55), Color.FromArgb(78, 150, 30) }
            };
            g.FillRectangle(f, r);
        }
        using var kalem = new Pen(Color.FromArgb(84, 56, 71), 3);
        g.DrawRectangle(kalem, r.X, r.Y, r.Width, r.Height);
    }

    // ----------------------------------------------------------- Kuş

    private void KusCiz(Graphics g)
    {
        var k = _oyun.Kus;
        var onceki = g.Transform;
        g.TranslateTransform((float)k.X, (float)k.Y);
        g.RotateTransform((float)k.Aci);

        using var govdeKalem = new Pen(Color.FromArgb(84, 56, 71), 2.5f) { LineJoin = LineJoin.Round };

        // Gövde
        var govde = new RectangleF(-18, -14, 36, 28);
        using (var f = new LinearGradientBrush(govde, Color.FromArgb(255, 226, 90), Color.FromArgb(247, 178, 40), 90f))
            g.FillEllipse(f, govde);
        g.DrawEllipse(govdeKalem, govde);

        // Karın
        using (var karin = new SolidBrush(Color.FromArgb(255, 245, 205)))
            g.FillEllipse(karin, -8, 3, 20, 9);

        // Kanat (çırpma animasyonu)
        float kanatY = 3 + 5 * MathF.Sin((float)_kanatFazi);
        var kanat = new RectangleF(-15, kanatY - 6, 20, 12);
        using (var kb = new SolidBrush(Color.FromArgb(255, 250, 215))) g.FillEllipse(kb, kanat);
        g.DrawEllipse(govdeKalem, kanat);

        // Göz
        g.FillEllipse(Brushes.White, 5, -12, 13, 13);
        g.DrawEllipse(govdeKalem, 5, -12, 13, 13);
        g.FillEllipse(Brushes.Black, 11, -8, 5, 5);

        // Gaga
        var gaga = new[] { new PointF(14, -1), new PointF(28, 3), new PointF(14, 9) };
        using (var gb = new SolidBrush(Color.FromArgb(244, 96, 40))) g.FillPolygon(gb, gaga);
        g.DrawPolygon(govdeKalem, gaga);

        g.Transform = onceki;
    }

    // ----------------------------------------------------------- Yazılar ve katmanlar

    private static void KonturluYazi(Graphics g, string metin, float punto, float merkezX, float y, Color dolgu, float kontur = 5f, FontStyle stil = FontStyle.Bold)
    {
        using var yol = new GraphicsPath();
        using var fmt = new StringFormat { Alignment = StringAlignment.Center };
        yol.AddString(metin, Yazi, (int)stil, g.DpiY * punto / 72f, new PointF(merkezX, y), fmt);
        using var kalem = new Pen(Color.FromArgb(84, 56, 71), kontur) { LineJoin = LineJoin.Round };
        g.DrawPath(kalem, yol);
        using var f = new SolidBrush(dolgu);
        g.FillPath(f, yol);
    }

    private void SkorCiz(Graphics g)
    {
        if (_oyun.Durum != OyunDurumu.Oynaniyor && !_oyun.Duraklatildi) return;
        KonturluYazi(g, _oyun.Skor.ToString(), 34, (float)_oyun.Genislik / 2, 24, Color.White, 6f);
    }

    private void HazirCiz(Graphics g)
    {
        float cx = (float)_oyun.Genislik / 2;
        KonturluYazi(g, "FLAPPY BIRD", 30, cx, 95, Color.FromArgb(255, 200, 40), 7f);
        using var kutu = new SolidBrush(Color.FromArgb(150, 0, 0, 0));
        var alan = new RectangleF(cx - 150, (float)_oyun.ZeminY - 170, 300, 70);
        using (var yol = YuvarlakDikdortgen(alan, 14)) g.FillPath(kutu, yol);
        using var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var yaziFont = new Font("Segoe UI", 11f, FontStyle.Bold);
        g.DrawString("Başlamak için BOŞLUK tuşuna bas\nveya fareyle tıkla", yaziFont, Brushes.White, alan, fmt);
        if (_oyun.EnYuksekSkor > 0)
            KonturluYazi(g, $"En yüksek: {_oyun.EnYuksekSkor}", 14, cx, 140 + 30, Color.White, 4f);
    }

    private void OyunBittiCiz(Graphics g)
    {
        using (var karart = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
            g.FillRectangle(karart, 0, 0, (float)_oyun.Genislik, (float)_oyun.Yukseklik);

        var k = Kart;
        using (var golge = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
        using (var yol = YuvarlakDikdortgen(new RectangleF(k.X + 4, k.Y + 6, k.Width, k.Height), 18)) g.FillPath(golge, yol);
        using (var yol = YuvarlakDikdortgen(k, 18))
        using (var f = new SolidBrush(Color.FromArgb(255, 249, 228)))
        using (var kalem = new Pen(Color.FromArgb(84, 56, 71), 4)) { g.FillPath(f, yol); g.DrawPath(kalem, yol); }

        float cx = k.X + k.Width / 2;
        KonturluYazi(g, "OYUN BİTTİ", 22, cx, k.Y + 12, Color.FromArgb(240, 90, 60), 5f);

        using var fmt = new StringFormat { Alignment = StringAlignment.Center };
        using var etiket = new Font("Segoe UI", 11f, FontStyle.Bold);
        using var deger = new Font("Segoe UI", 24f, FontStyle.Bold);
        using var koyu = new SolidBrush(Color.FromArgb(84, 56, 71));
        g.DrawString("SKOR", etiket, koyu, cx - 70, k.Y + 78, fmt);
        g.DrawString(_oyun.Skor.ToString(), deger, koyu, cx - 70, k.Y + 98, fmt);
        g.DrawString("EN YÜKSEK", etiket, koyu, cx + 70, k.Y + 78, fmt);
        g.DrawString(_oyun.EnYuksekSkor.ToString(), deger, koyu, cx + 70, k.Y + 98, fmt);

        if (_oyun.YeniRekor)
            using (var altin = new Font("Segoe UI", 11f, FontStyle.Bold))
                g.DrawString("★ YENİ REKOR! ★", altin, Brushes.DarkOrange, cx, k.Y + 140, fmt);

        using var kucuk = new Font("Segoe UI", 9f);
        g.DrawString("Enter / R tuşu ile de başlayabilirsin", kucuk, Brushes.DimGray, cx, k.Bottom - 26, fmt);
    }

    private void DuraklatCiz(Graphics g)
    {
        using (var karart = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
            g.FillRectangle(karart, 0, 0, (float)_oyun.Genislik, (float)_oyun.Yukseklik);
        float cx = (float)_oyun.Genislik / 2;
        KonturluYazi(g, "DURAKLATILDI", 24, cx, (float)_oyun.Yukseklik / 2 - 50, Color.White, 6f);
        using var fmt = new StringFormat { Alignment = StringAlignment.Center };
        using var font = new Font("Segoe UI", 11f, FontStyle.Bold);
        g.DrawString("Devam etmek için P veya Esc", font, Brushes.White, cx, (float)_oyun.Yukseklik / 2 + 10, fmt);
    }

    private static GraphicsPath YuvarlakDikdortgen(RectangleF r, float yaricap)
    {
        float d = yaricap * 2;
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, d, d, 180, 90);
        yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
