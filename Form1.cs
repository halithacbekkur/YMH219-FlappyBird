using System.Diagnostics;

namespace YMH219_FlappyBird;

public class Form1 : Form
{
    private readonly Oyun _oyun = new(420, 640, 80);
    private readonly OyunPaneli _panel;
    private readonly Button _btnYeni = new();
    private readonly System.Windows.Forms.Timer _zamanlayici = new() { Interval = 10 };
    private readonly Stopwatch _saat = new();
    private readonly string _rekorDosyasi = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-FlappyBird", "enyuksek.txt");

    private long _sonTik;
    private bool _tusBasili;
    private OyunDurumu _oncekiDurum = OyunDurumu.Hazir;

    public Form1()
    {
        Text = "Flappy Bird - YMH219";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size((int)_oyun.Genislik, (int)_oyun.Yukseklik);
        KeyPreview = true;
        DoubleBuffered = true;

        _panel = new OyunPaneli(_oyun) { Dock = DockStyle.Fill };
        Controls.Add(_panel);

        _btnYeni.Text = "YENİ OYUN";
        _btnYeni.FlatStyle = FlatStyle.Flat;
        _btnYeni.FlatAppearance.BorderSize = 3;
        _btnYeni.FlatAppearance.BorderColor = Color.FromArgb(84, 56, 71);
        _btnYeni.BackColor = Color.FromArgb(250, 160, 30);
        _btnYeni.ForeColor = Color.White;
        _btnYeni.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
        _btnYeni.Cursor = Cursors.Hand;
        _btnYeni.TabStop = false;
        _btnYeni.Visible = false;
        _btnYeni.Click += (_, _) => YeniOyun();
        _panel.Controls.Add(_btnYeni);

        _panel.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) _oyun.Zipla(); };
        _panel.Resize += (_, _) => ButonuYerlestir();
        KeyDown += TusIsle;
        KeyUp += (_, e) => { if (e.KeyCode is Keys.Space or Keys.Up or Keys.W) _tusBasili = false; };

        _zamanlayici.Tick += (_, _) => Adim();
        Load += (_, _) =>
        {
            RekoruYukle();
            ButonuYerlestir();
            _saat.Start();
            _sonTik = _saat.ElapsedTicks;
            _zamanlayici.Start();
        };
    }

    private void TusIsle(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Space:
            case Keys.Up:
            case Keys.W:
                if (!_tusBasili) _oyun.Zipla(); // tuşa basılı tutunca tekrar etmesin
                _tusBasili = true;
                break;
            case Keys.Enter:
                if (_oyun.Durum == OyunDurumu.OyunBitti) YeniOyun();
                break;
            case Keys.R:
                YeniOyun();
                break;
            case Keys.P:
            case Keys.Escape:
                _oyun.DuraklatDegistir();
                break;
            default:
                return;
        }
        e.Handled = true;
        e.SuppressKeyPress = true; // odaktaki düğmenin Boşluk ile tetiklenmesini engeller
    }

    private void Adim()
    {
        long simdi = _saat.ElapsedTicks;
        double dt = (simdi - _sonTik) / (double)Stopwatch.Frequency;
        _sonTik = simdi;

        _oyun.Guncelle(dt);
        _panel.Ilerle(dt);

        if (_oyun.Durum != _oncekiDurum)
        {
            if (_oyun.Durum == OyunDurumu.OyunBitti) RekoruKaydet();
            _btnYeni.Visible = _oyun.Durum == OyunDurumu.OyunBitti;
            _oncekiDurum = _oyun.Durum;
        }
    }

    private void YeniOyun()
    {
        _oyun.Sifirla();
        _btnYeni.Visible = false;
        _oncekiDurum = OyunDurumu.Hazir;
        _panel.Focus();
    }

    private void ButonuYerlestir()
    {
        var kart = _panel.KartPiksel;
        int w = (int)(kart.Width * 0.7), h = Math.Max(40, (int)(kart.Height * 0.16));
        _btnYeni.SetBounds(kart.X + (kart.Width - w) / 2, kart.Y + (int)(kart.Height * 0.66), w, h);
    }

    // ---------------- En yüksek skor kalıcılığı

    private void RekoruYukle()
    {
        try
        {
            if (File.Exists(_rekorDosyasi) && int.TryParse(File.ReadAllText(_rekorDosyasi).Trim(), out int r) && r > 0)
                _oyun.EnYuksekSkor = r;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* rekor yüklenemezse sıfırdan başlanır */ }
    }

    private void RekoruKaydet()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_rekorDosyasi)!);
            File.WriteAllText(_rekorDosyasi, _oyun.EnYuksekSkor.ToString());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Text = "Flappy Bird - YMH219 (rekor kaydedilemedi)";
        }
    }
}

