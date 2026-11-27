namespace YMH219_FlappyBird;

public enum OyunDurumu { Hazir, Oynaniyor, OyunBitti }

/// <summary>Arayüzden bağımsız oyun mantığı: fizik, engeller, çarpışma, skor ve durum yönetimi.</summary>
public class Oyun
{
    // Ayarlar (piksel ve saniye cinsinden)
    public const double Yercekimi = 1800;
    public const double ZiplamaHizi = -560;
    public const double MaksDusus = 900;
    public const double BaslangicHizi = 190;
    public const double BoruGenislik = 72;
    public const double BoslukYuksekligi = 170;
    public const double BoruAralik = 250;
    private const double BoruMargin = 60;

    private readonly Random _rastgele;
    private double _sonBoslukY;
    private double _zaman;

    public double Genislik { get; }
    public double Yukseklik { get; }
    public double ZeminYuksekligi { get; }

    public Kus Kus { get; private set; }
    public List<Boru> Borular { get; } = new();
    public OyunDurumu Durum { get; private set; } = OyunDurumu.Hazir;
    public bool Duraklatildi { get; private set; }
    public int Skor { get; private set; }
    public int EnYuksekSkor { get; set; }
    public bool YeniRekor { get; private set; }

    /// <summary>Şu anki boru hızı; skor arttıkça biraz hızlanır.</summary>
    public double BoruHizi => BaslangicHizi + Math.Min(Skor * 4, 90);

    public double ZeminY => Yukseklik - ZeminYuksekligi;

    public Oyun(double genislik = 480, double yukseklik = 720, double zeminYuksekligi = 90, int? tohum = null)
    {
        Genislik = genislik;
        Yukseklik = yukseklik;
        ZeminYuksekligi = zeminYuksekligi;
        _rastgele = tohum.HasValue ? new Random(tohum.Value) : new Random();
        Kus = new Kus(genislik * 0.28, BaslangicY);
    }

    private double BaslangicY => (Yukseklik - ZeminYuksekligi) / 2;

    /// <summary>Yeni oyun başlatır (skor ve engeller sıfırlanır, en yüksek skor korunur).</summary>
    public void Sifirla()
    {
        Kus = new Kus(Genislik * 0.28, BaslangicY);
        Borular.Clear();
        Skor = 0;
        YeniRekor = false;
        Duraklatildi = false;
        _zaman = 0;
        _sonBoslukY = BaslangicY;
        Durum = OyunDurumu.Hazir;
    }

    /// <summary>Boşluk/tıklama: hazırsa oyunu başlatır, oynuyorsa kuşu zıplatır.</summary>
    public void Zipla()
    {
        if (Duraklatildi) return;
        if (Durum == OyunDurumu.Hazir)
        {
            Durum = OyunDurumu.Oynaniyor;
            _sonBoslukY = BaslangicY;
            BoruEkle(Genislik + 120);
        }
        if (Durum == OyunDurumu.Oynaniyor) Kus.Zipla(ZiplamaHizi);
    }

    public void DuraklatDegistir()
    {
        if (Durum == OyunDurumu.Oynaniyor) Duraklatildi = !Duraklatildi;
    }

    /// <summary>Oyunu dt saniye ilerletir.</summary>
    public void Guncelle(double dt)
    {
        if (Duraklatildi) return;
        dt = Math.Min(dt, 0.05); // gecikme anında kuşun duvardan geçmesini önler
        _zaman += dt;

        switch (Durum)
        {
            case OyunDurumu.Hazir:
                // Başlamadan önce kuş yerinde hafifçe sallanır
                Kus.Y = BaslangicY + Math.Sin(_zaman * 4) * 8;
                break;

            case OyunDurumu.Oynaniyor:
                Kus.Guncelle(dt, Yercekimi, MaksDusus);
                BorulariIlerlet(dt);
                CarpismaKontrol();
                break;

            case OyunDurumu.OyunBitti:
                // Ölen kuş yere düşer
                if (Kus.Y + Kus.Yaricap < ZeminY)
                {
                    Kus.Guncelle(dt, Yercekimi, MaksDusus);
                    if (Kus.Y + Kus.Yaricap > ZeminY) Kus.Y = ZeminY - Kus.Yaricap;
                }
                break;
        }
    }

    private void BorulariIlerlet(double dt)
    {
        double hiz = BoruHizi;
        foreach (var b in Borular) b.X -= hiz * dt;

        // Yeterli boşluk oluştuysa yeni boru ekle
        if (Borular.Count == 0 || Borular[^1].X < Genislik - BoruAralik)
            BoruEkle(Genislik + BoruGenislik);

        // Ekran dışına çıkanları sil
        Borular.RemoveAll(b => b.Sag < 0);

        // Geçilen boruyu skora ekle
        foreach (var b in Borular)
        {
            if (!b.Gecildi && b.Sag < Kus.X - Kus.Yaricap)
            {
                b.Gecildi = true;
                Skor++;
                if (Skor > EnYuksekSkor) { EnYuksekSkor = Skor; YeniRekor = true; }
            }
        }
    }

    private void BoruEkle(double x)
    {
        double enAz = BoruMargin + BoslukYuksekligi / 2;
        double enCok = ZeminY - BoruMargin - BoslukYuksekligi / 2;
        // Ardışık boşluklar çok uzak olmasın: oyun her zaman geçilebilir kalır
        double alt = Math.Max(enAz, _sonBoslukY - 170);
        double ust = Math.Min(enCok, _sonBoslukY + 170);
        double merkez = alt + _rastgele.NextDouble() * (ust - alt);
        _sonBoslukY = merkez;
        Borular.Add(new Boru(x, BoruGenislik, merkez, BoslukYuksekligi));
    }

    private void CarpismaKontrol()
    {
        // Tavana çarpınca takılır (ölmez), zemine veya boruya çarpınca oyun biter
        if (Kus.Y - Kus.Yaricap < 0)
        {
            Kus.Y = Kus.Yaricap;
            if (Kus.HizY < 0) Kus.HizY = 0;
        }

        // Çarpışmada biraz tolerans: görsel olarak değmeden ölünmesin
        const double tolerans = 3;
        double r = Kus.Yaricap - tolerans;

        if (Kus.Y + Kus.Yaricap >= ZeminY)
        {
            Kus.Y = ZeminY - Kus.Yaricap;
            OyunuBitir();
            return;
        }
        foreach (var b in Borular)
        {
            if (b.Carpisiyor(Kus.X, Kus.Y, r, ZeminY))
            {
                OyunuBitir();
                return;
            }
        }
    }

    private void OyunuBitir()
    {
        Durum = OyunDurumu.OyunBitti;
        if (Skor > EnYuksekSkor) EnYuksekSkor = Skor;
    }
}
