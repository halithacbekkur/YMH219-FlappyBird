namespace YMH219_FlappyBird;

/// <summary>Oyuncunun kontrol ettiği kuş. Yer çekimi ve zıplama fiziğini kendi içinde yönetir.</summary>
public class Kus
{
    public const double Yaricap = 16;

    public double X { get; set; }
    public double Y { get; set; }

    /// <summary>Dikey hız (piksel/sn). Negatif = yukarı.</summary>
    public double HizY { get; set; }

    public Kus(double x, double y)
    {
        X = x;
        Y = y;
    }

    /// <summary>Çizim için kuşun burun eğimi (derece): yükselirken yukarı, düşerken aşağı bakar.</summary>
    public double Aci => Math.Clamp(HizY / 10.0, -25, 80);

    public void Guncelle(double dt, double yercekimi, double maksDusus)
    {
        HizY = Math.Min(HizY + yercekimi * dt, maksDusus);
        Y += HizY * dt;
    }

    public void Zipla(double ziplamaHizi) => HizY = ziplamaHizi;
}
