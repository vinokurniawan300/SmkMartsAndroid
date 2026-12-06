using Microsoft.Maui.Controls.Shapes;
using SmkMart.Services;

namespace SmkMart.Mobile.Ui;

public enum Gaya { Terisi, Tonal, Garis, Teks, Tersier, Bahaya }

public static class M3
{
    public static readonly Color Primary = Color.FromRgb(35, 106, 74);
    public static readonly Color PrimaryDark = Color.FromRgb(24, 88, 60);
    public static readonly Color PrimaryContainer = Color.FromRgb(176, 240, 205);
    public static readonly Color OnPrimaryContainer = Color.FromRgb(0, 33, 19);
    public static readonly Color SecondaryContainer = Color.FromRgb(209, 232, 216);
    public static readonly Color OnSecondaryContainer = Color.FromRgb(12, 31, 21);
    public static readonly Color TertiaryContainer = Color.FromRgb(255, 222, 160);
    public static readonly Color OnTertiaryContainer = Color.FromRgb(38, 25, 0);
    public static readonly Color Latar = Color.FromRgb(236, 241, 235);
    public static readonly Color Putih = Colors.White;
    public static readonly Color Tinggi = Color.FromRgb(229, 235, 228);
    public static readonly Color Outline = Color.FromRgb(112, 121, 115);
    public static readonly Color OutlineRingan = Color.FromRgb(218, 226, 219);
    public static readonly Color OnSurface = Color.FromRgb(25, 29, 26);
    public static readonly Color OnSurfaceVariant = Color.FromRgb(64, 73, 67);
    public static readonly Color OnPrimarySoft = Color.FromRgb(205, 228, 215);
    public static readonly Color Error = Color.FromRgb(186, 26, 26);
    public static readonly Color ErrorContainer = Color.FromRgb(255, 218, 214);
    public static readonly Color AmanContainer = Color.FromRgb(214, 243, 226);

    public static Label Teks(string teks, double ukuran = 14, bool tebal = false, Color? warna = null,
                             TextAlignment rata = TextAlignment.Start)
    {
        return new Label
        {
            Text = teks,
            FontSize = ukuran,
            FontAttributes = tebal ? FontAttributes.Bold : FontAttributes.None,
            TextColor = warna ?? OnSurface,
            HorizontalTextAlignment = rata,
            LineBreakMode = LineBreakMode.WordWrap
        };
    }

    public static Border Kartu(View isi, Color? warna = null, double radius = 24, double padding = 16)
    {
        return new Border
        {
            Content = isi,
            BackgroundColor = warna ?? Putih,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(radius) },
            Padding = new Thickness(padding)
        };
    }

    public static Button Tombol(string teks, Action klik, Gaya gaya = Gaya.Terisi, double tinggi = 48)
    {
        int pil = (int)(tinggi / 2);
        var b = new Button
        {
            Text = teks,
            HeightRequest = tinggi,
            CornerRadius = pil,
            FontAttributes = FontAttributes.Bold,
            FontSize = 14,
            Padding = new Thickness(22, 0),
            BorderWidth = 0,
            TextTransform = TextTransform.None
        };

        switch (gaya)
        {
            case Gaya.Terisi:
                b.BackgroundColor = Primary;
                b.TextColor = Colors.White;
                break;
            case Gaya.Tonal:
                b.BackgroundColor = SecondaryContainer;
                b.TextColor = OnSecondaryContainer;
                break;
            case Gaya.Garis:
                b.BackgroundColor = Colors.Transparent;
                b.TextColor = Primary;
                b.BorderColor = Outline;
                b.BorderWidth = 1;
                break;
            case Gaya.Teks:
                b.BackgroundColor = Colors.Transparent;
                b.TextColor = Primary;
                break;
            case Gaya.Tersier:
                b.BackgroundColor = TertiaryContainer;
                b.TextColor = OnTertiaryContainer;
                break;
            case Gaya.Bahaya:
                b.BackgroundColor = Error;
                b.TextColor = Colors.White;
                break;
        }

        b.Pressed += (s, e) => b.CornerRadius = 12;
        b.Released += (s, e) => b.CornerRadius = pil;
        b.Clicked += (s, e) => klik();
        return b;
    }

    public static Grid DuaKolom(View kiri, View kanan)
    {
        var g = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            ColumnSpacing = 10
        };
        Grid.SetColumn(kiri, 0);
        Grid.SetColumn(kanan, 1);
        g.Children.Add(kiri);
        g.Children.Add(kanan);
        return g;
    }

    public static Border Pil(string teks, Color latar, Color warna, double ukuran = 12)
    {
        return new Border
        {
            BackgroundColor = latar,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(12) },
            Padding = new Thickness(10, 4),
            HorizontalOptions = LayoutOptions.Start,
            Content = Teks(teks, ukuran, true, warna)
        };
    }

    public static Entry BuatEntry(Keyboard? keyboard = null, bool sandi = false) => new()
    {
        Keyboard = keyboard ?? Keyboard.Default,
        IsPassword = sandi,
        TextColor = OnSurface,
        PlaceholderColor = Outline,
        BackgroundColor = Colors.Transparent,
        FontSize = 16
    };

    public static Border KotakBidang(View isi)
    {
        return new Border
        {
            Content = isi,
            BackgroundColor = Colors.White,
            Stroke = Outline,
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(16) },
            Padding = new Thickness(14, 2)
        };
    }

    public static void Fokus(Border kotak, View sumber, Action<bool>? ubah = null)
    {
        sumber.Focused += (s, e) =>
        {
            kotak.Stroke = Primary;
            kotak.StrokeThickness = 2;
        };
        sumber.Unfocused += (s, e) =>
        {
            kotak.Stroke = Outline;
            kotak.StrokeThickness = 1;
        };
    }
}

public class Kolom : VerticalStackLayout
{
    public Entry Isi { get; }

    public Kolom(string label, string? petunjuk = null, Keyboard? keyboard = null, bool sandi = false, bool bacaSaja = false)
    {
        Spacing = 4;
        Isi = M3.BuatEntry(keyboard, sandi);
        Isi.Placeholder = petunjuk;
        Isi.IsReadOnly = bacaSaja;
        var kotak = M3.KotakBidang(Isi);
        if (bacaSaja) kotak.BackgroundColor = M3.Tinggi;
        M3.Fokus(kotak, Isi);
        Children.Add(M3.Teks(label, 12, true, M3.OnSurfaceVariant));
        Children.Add(kotak);
    }

    public string Teks
    {
        get => Isi.Text ?? "";
        set => Isi.Text = value;
    }

    public int Angka
    {
        get
        {
            var digit = new string((Isi.Text ?? "").Where(char.IsDigit).ToArray());
            return int.TryParse(digit, out var v) ? v : 0;
        }
        set => Isi.Text = value.ToString();
    }

    public static Kolom Bilangan(string label, int nilai = 0) =>
        new(label, "0", Keyboard.Numeric) { Angka = nilai };
}

public class Pilihan<T> : VerticalStackLayout
{
    private List<T> _data = new();
    public Picker Isi { get; }
    public event Action? Berubah;

    public Pilihan(string label)
    {
        Spacing = 4;
        Isi = new Picker { TextColor = M3.OnSurface, BackgroundColor = Colors.Transparent, FontSize = 16 };
        var kotak = M3.KotakBidang(Isi);
        M3.Fokus(kotak, Isi);
        Isi.SelectedIndexChanged += (s, e) => Berubah?.Invoke();
        Children.Add(M3.Teks(label, 12, true, M3.OnSurfaceVariant));
        Children.Add(kotak);
    }

    public void Isikan(IEnumerable<T> data, Func<T, string> teks, int pilih = 0)
    {
        _data = data.ToList();
        Isi.ItemsSource = _data.Select(teks).ToList();
        Isi.SelectedIndex = _data.Count == 0 ? -1 : Math.Clamp(pilih, 0, _data.Count - 1);
    }

    public T? Terpilih => Isi.SelectedIndex >= 0 && Isi.SelectedIndex < _data.Count ? _data[Isi.SelectedIndex] : default;

    public int Indeks
    {
        get => Isi.SelectedIndex;
        set => Isi.SelectedIndex = value;
    }
}

public class KolomTanggal : VerticalStackLayout
{
    public DatePicker Isi { get; }

    public KolomTanggal(string label)
    {
        Spacing = 4;
        Isi = new DatePicker { Format = "yyyy-MM-dd", TextColor = M3.OnSurface, BackgroundColor = Colors.Transparent, FontSize = 16 };
        Isi.Date = DateTime.Today;
        var kotak = M3.KotakBidang(Isi);
        M3.Fokus(kotak, Isi);
        Children.Add(M3.Teks(label, 12, true, M3.OnSurfaceVariant));
        Children.Add(kotak);
    }

    public DateTime Nilai
    {
        get
        {
            var d = Convert.ToDateTime((object?)Isi.Date);
            return d.Year < 1900 ? DateTime.Today : d;
        }
        set => Isi.Date = value;
    }

    public string Teks => Fmt.Tanggal(Nilai);
}

public static class Dlg
{
    public static Page? Halaman
    {
        get
        {
            var p = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (p == null) return null;
            return p.Navigation.ModalStack.LastOrDefault() ?? p;
        }
    }

    public static Task Info(string pesan) =>
        Halaman?.DisplayAlertAsync("Informasi", pesan, "OK") ?? Task.CompletedTask;

    public static Task Peringatan(string pesan) =>
        Halaman?.DisplayAlertAsync("Peringatan", pesan, "OK") ?? Task.CompletedTask;

    public static async Task<bool> Konfirmasi(string pesan)
    {
        var h = Halaman;
        return h != null && await h.DisplayAlertAsync("Konfirmasi", pesan, "Ya", "Batal");
    }

    public static async Task<string?> Pilih(string judul, params string[] opsi)
    {
        var h = Halaman;
        if (h == null) return null;
        return await h.DisplayActionSheetAsync(judul, "Batal", null, opsi);
    }

    public static async Task<string?> Isian(string judul, string pesan, string awal = "1")
    {
        var h = Halaman;
        if (h == null) return null;
        return await h.DisplayPromptAsync(judul, pesan, "Tambah", "Batal", "1", 6, Keyboard.Numeric, awal);
    }

    public static Task Buka(Page halaman)
    {
        var h = Halaman;
        return h == null ? Task.CompletedTask : h.Navigation.PushModalAsync(halaman);
    }

    public static Task Tutup()
    {
        var h = Halaman;
        return h == null ? Task.CompletedTask : h.Navigation.PopModalAsync();
    }

    public static bool Coba(Action aksi)
    {
        try
        {
            aksi();
            return true;
        }
        catch (AturanException ex)
        {
            _ = Peringatan(ex.Message);
            return false;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _ = Peringatan("Gagal mengakses file data:\n" + ex.Message);
            return false;
        }
    }
}

public class Segmen : HorizontalStackLayout
{
    private readonly string[] _label;
    private int _indeks;
    public event Action<int>? Berubah;

    public Segmen(params string[] label)
    {
        _label = label;
        Spacing = 6;
        Gambar();
    }

    public int Indeks
    {
        get => _indeks;
        set
        {
            _indeks = value;
            Gambar();
            Berubah?.Invoke(value);
        }
    }

    private void Gambar()
    {
        Children.Clear();
        for (int i = 0; i < _label.Length; i++)
        {
            int idx = i;
            bool aktif = i == _indeks;
            var chip = new Button
            {
                Text = _label[i],
                HeightRequest = 38,
                CornerRadius = 19,
                FontSize = 13,
                FontAttributes = aktif ? FontAttributes.Bold : FontAttributes.None,
                Padding = new Thickness(16, 0),
                TextTransform = TextTransform.None,
                BackgroundColor = aktif ? M3.PrimaryContainer : Colors.Transparent,
                TextColor = aktif ? M3.OnPrimaryContainer : M3.OnSurfaceVariant,
                BorderColor = aktif ? M3.PrimaryContainer : M3.Outline,
                BorderWidth = aktif ? 0 : 1
            };
            chip.Clicked += (s, e) => Indeks = idx;
            Children.Add(chip);
        }
    }
}
