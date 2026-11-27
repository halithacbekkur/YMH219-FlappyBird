namespace YMH219_FlappyBird;

/// <summary>Üst ve alt borudan oluşan, ortasında boşluk bulunan engel.</summary>
public class Boru
{
    public double X { get; set; }
    public double Genislik { get; }
    public double BoslukMerkezY { get; }
    public double BoslukYuksekligi { get; }

    /// <summary>Kuş bu boruyu geçti mi? (Skor bir kez artsın diye.)</summary>
    public bool Gecildi { get; set; }

    public Boru(double x, double genislik, double boslukMerkezY, double boslukYuksekligi)
    {
        X = x;
        Genislik = genislik;
        BoslukMerkezY = boslukMerkezY;
        BoslukYuksekligi = boslukYuksekligi;
    }

    public double BoslukUst => BoslukMerkezY - BoslukYuksekligi / 2;
    public double BoslukAlt => BoslukMerkezY + BoslukYuksekligi / 2;
    public double Sag => X + Genislik;

    /// <summary>Dairesel kuşun bu boruya (üst veya alt gövdeye) çarpıp çarpmadığını söyler.</summary>
    public bool Carpisiyor(double kusX, double kusY, double yaricap, double zeminY)
    {
        return DaireDikdortgen(kusX, kusY, yaricap, X, 0, Genislik, BoslukUst)
            || DaireDikdortgen(kusX, kusY, yaricap, X, BoslukAlt, Genislik, zeminY - BoslukAlt);
    }

    private static bool DaireDikdortgen(double cx, double cy, double r, double rx, double ry, double rw, double rh)
    {
        double enYakinX = Math.Clamp(cx, rx, rx + rw);
        double enYakinY = Math.Clamp(cy, ry, ry + rh);
        double dx = cx - enYakinX, dy = cy - enYakinY;
        return dx * dx + dy * dy < r * r;
    }
}
