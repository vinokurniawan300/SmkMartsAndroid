using Microsoft.Maui.Controls.Shapes;
using SmkMart.Mobile.Ui;
using SmkMart.Models;
using SmkMart.Services;

namespace SmkMart.Mobile.Pages;

public class LoginPage : ContentPage
{
    private static readonly Color Permukaan = Color.FromArgb("#F7FAF4");
    private static readonly Color PermukaanRendah = Color.FromArgb("#F1F5EE");
    private static readonly Color PermukaanKontainer = Color.FromArgb("#EBEFE9");
    private static readonly Color PermukaanTinggi = Color.FromArgb("#E5E9E3");
    private static readonly Color GarisRingan = Color.FromArgb("#BFC9BF");
    private static readonly Color GarisRinganSamar = Color.FromRgba(191, 201, 191, 128);
    private static readonly Color GarisKartu = Color.FromRgba(191, 201, 191, 153);
    private static readonly Color Utama = Color.FromArgb("#005230");
    private static readonly Color UtamaKontainer = Color.FromArgb("#146C43");
    private static readonly Color PadaUtamaKontainer = Color.FromArgb("#98EAB7");
    private static readonly Color Teks = Color.FromArgb("#181D19");
    private static readonly Color TeksVariasi = Color.FromArgb("#3F4941");
    private static readonly Color Galat = Color.FromArgb("#BA1A1A");
    private static readonly Color GalatKontainer = Color.FromArgb("#FFDAD6");
    private static readonly Color PadaGalatKontainer = Color.FromArgb("#93000A");

    private static readonly (string Peran, string Ikon)[] DaftarPeran =
    {
        (Peran.Kasir, "🧾"),
        (Peran.Admin, "🛡️"),
        (Peran.Gudang, "📦")
    };

    private readonly DataStore _store;
    private readonly Entry _username;
    private readonly Entry _password;
    private readonly Label _ikonMata;
    private readonly Border _umpan;
    private readonly Label _umpanIkon;
    private readonly Label _umpanTeks;
    private readonly List<(string Peran, Border Chip, Label Teks)> _chip = new();
    private string _peran = Peran.Kasir;
    private bool _sibuk;

    public LoginPage(DataStore store)
    {
        _store = store;
        BackgroundColor = Permukaan;
        SafeAreaEdges = SafeAreaEdges.Container;

        _username = BuatEntry("Masukkan username", Keyboard.Text, false);
        _password = BuatEntry("Masukkan kata sandi", Keyboard.Default, true);
        _ikonMata = new Label
        {
            Text = "👁",
            FontSize = 18,
            TextColor = TeksVariasi,
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center,
            WidthRequest = 36,
            HeightRequest = 36,
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalTextAlignment = TextAlignment.Center
        };
        _ikonMata.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(GantiTampilanSandi) });

        _umpanIkon = new Label { FontSize = 18, VerticalOptions = LayoutOptions.Start };
        _umpanTeks = new Label { FontSize = 14, LineBreakMode = LineBreakMode.WordWrap, VerticalOptions = LayoutOptions.Center };
        _umpan = new Border
        {
            IsVisible = false,
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(16) },
            Padding = new Thickness(16, 12),
            Content = new HorizontalStackLayout
            {
                Spacing = 10,
                Children = { _umpanIkon, _umpanTeks }
            }
        };

        _password.Completed += (s, e) => _ = Masuk();
        _username.Completed += (s, e) => _password.Focus();

        var tombolMasuk = new Button
        {
            Text = "➜  Masuk ke SMK Mart",
            HeightRequest = 54,
            CornerRadius = 27,
            BackgroundColor = Utama,
            TextColor = Colors.White,
            FontSize = 14,
            FontAttributes = FontAttributes.Bold,
            BorderWidth = 0,
            TextTransform = TextTransform.None,
            Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.18f, Radius = 6, Offset = new Point(0, 2) }
        };
        tombolMasuk.Pressed += (s, e) => _ = tombolMasuk.ScaleToAsync(0.98, 90);
        tombolMasuk.Released += (s, e) => _ = tombolMasuk.ScaleToAsync(1, 90);
        tombolMasuk.Clicked += (s, e) => _ = Masuk();

        var kartu = new Border
        {
            BackgroundColor = Colors.White,
            Stroke = GarisKartu,
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(24) },
            Padding = new Thickness(24),
            Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.06f, Radius = 6, Offset = new Point(0, 2) },
            Content = new VerticalStackLayout
            {
                Spacing = 16,
                Children =
                {
                    BuatBidang("Username", "👤", _username, null),
                    BuatBidang("Kata sandi", "🔒", _password, _ikonMata),
                    _umpan,
                    tombolMasuk
                }
            }
        };

        var isi = new VerticalStackLayout
        {
            Padding = new Thickness(24, 24, 24, 20),
            Spacing = 24,
            Children =
            {
                BuatHero(),
                kartu,
                new Label
                {
                    Text = "SMK Mart Mobile • Operasional Koperasi Sekolah",
                    FontSize = 12,
                    TextColor = TeksVariasi,
                    HorizontalTextAlignment = TextAlignment.Center,
                    Margin = new Thickness(0, 8, 0, 0)
                }
            }
        };

        Content = new ScrollView { Content = isi };
        PilihPeran(Peran.Kasir);
    }

    private View BuatHero()
    {
        var logo = new Border
        {
            WidthRequest = 112,
            HeightRequest = 112,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(20) },
            Content = new Image { Source = "logo.png", Aspect = Aspect.AspectFill }
        };

        var bingkai = new Border
        {
            BackgroundColor = PermukaanRendah,
            Stroke = GarisRinganSamar,
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(24) },
            Padding = new Thickness(4),
            HorizontalOptions = LayoutOptions.Center,
            Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.06f, Radius = 4, Offset = new Point(0, 1) },
            Content = logo
        };

        var chip = new HorizontalStackLayout { Spacing = 8, HorizontalOptions = LayoutOptions.Center };
        foreach (var (peran, ikon) in DaftarPeran)
        {
            var label = new Label
            {
                Text = $"{ikon}  {peran}",
                FontSize = 12,
                FontAttributes = FontAttributes.Bold,
                VerticalTextAlignment = TextAlignment.Center
            };
            var pil = new Border
            {
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(20) },
                Padding = new Thickness(14, 8),
                Content = label
            };
            string nilai = peran;
            pil.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => PilihPeran(nilai)) });
            _chip.Add((peran, pil, label));
            chip.Children.Add(pil);
        }

        return new VerticalStackLayout
        {
            Spacing = 16,
            Children =
            {
                bingkai,
                new VerticalStackLayout
                {
                    Spacing = 4,
                    Children =
                    {
                        new Label
                        {
                            Text = "Masuk ke SMK Mart",
                            FontSize = 26,
                            FontAttributes = FontAttributes.Bold,
                            TextColor = Teks,
                            HorizontalTextAlignment = TextAlignment.Center
                        },
                        new Label
                        {
                            Text = "Silakan masuk menggunakan akun petugas untuk mengakses sistem toko.",
                            FontSize = 14,
                            TextColor = TeksVariasi,
                            HorizontalTextAlignment = TextAlignment.Center,
                            MaximumWidthRequest = 300
                        }
                    }
                },
                chip
            }
        };
    }

    private static Entry BuatEntry(string petunjuk, Keyboard keyboard, bool sandi) => new()
    {
        Placeholder = petunjuk,
        Keyboard = keyboard,
        IsPassword = sandi,
        TextColor = Teks,
        PlaceholderColor = TeksVariasi,
        BackgroundColor = Colors.Transparent,
        FontSize = 16,
        HeightRequest = 50,
        VerticalOptions = LayoutOptions.Center
    };

    private static View BuatBidang(string judul, string ikon, Entry entry, View? kanan)
    {
        var baris = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            ColumnSpacing = 8
        };

        var lambang = new Label
        {
            Text = ikon,
            FontSize = 18,
            VerticalOptions = LayoutOptions.Center,
            TextColor = TeksVariasi
        };
        baris.Add(lambang, 0, 0);
        baris.Add(entry, 1, 0);
        if (kanan != null) baris.Add(kanan, 2, 0);

        var kotak = new Border
        {
            BackgroundColor = PermukaanRendah,
            Stroke = GarisRingan,
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(16) },
            Padding = new Thickness(16, 0, kanan != null ? 8 : 16, 0),
            Content = baris
        };

        entry.Focused += (s, e) =>
        {
            kotak.Stroke = Utama;
            kotak.StrokeThickness = 2;
        };
        entry.Unfocused += (s, e) =>
        {
            kotak.Stroke = GarisRingan;
            kotak.StrokeThickness = 1;
        };

        return new VerticalStackLayout
        {
            Spacing = 4,
            Children =
            {
                new Label { Text = judul, FontSize = 12, FontAttributes = FontAttributes.Bold, TextColor = Teks },
                kotak
            }
        };
    }

    private void PilihPeran(string peran)
    {
        _peran = peran;
        foreach (var (nama, chip, label) in _chip)
        {
            bool aktif = nama == peran;
            chip.BackgroundColor = aktif ? UtamaKontainer : PermukaanRendah;
            chip.Stroke = aktif ? UtamaKontainer : GarisRingan;
            chip.StrokeThickness = aktif ? 0 : 1;
            label.TextColor = aktif ? PadaUtamaKontainer : TeksVariasi;
        }
    }

    private void GantiTampilanSandi()
    {
        _password.IsPassword = !_password.IsPassword;
        _ikonMata.Text = _password.IsPassword ? "👁" : "🙈";
    }

    private void TampilUmpan(string pesan, bool galat)
    {
        _umpan.IsVisible = true;
        _umpanTeks.Text = pesan;
        if (galat)
        {
            _umpan.BackgroundColor = GalatKontainer;
            _umpan.Stroke = Color.FromRgba(186, 26, 26, 77);
            _umpanIkon.Text = "⚠️";
            _umpanTeks.TextColor = PadaGalatKontainer;
        }
        else
        {
            _umpan.BackgroundColor = PermukaanKontainer;
            _umpan.Stroke = GarisRingan;
            _umpanIkon.Text = "ℹ️";
            _umpanTeks.TextColor = Teks;
        }
    }

    private async Task Masuk()
    {
        if (_sibuk) return;

        string nama = (_username.Text ?? "").Trim();
        string sandi = _password.Text ?? "";

        if (nama.Length == 0 || sandi.Trim().Length == 0)
        {
            TampilUmpan("Mohon lengkapi username dan kata sandi terlebih dahulu.", true);
            return;
        }

        var user = _store.Login(nama, sandi);
        if (user == null)
        {
            TampilUmpan("Username atau kata sandi salah!", true);
            _password.Text = "";
            _password.Focus();
            return;
        }

        if (!string.Equals(user.Role, _peran, StringComparison.OrdinalIgnoreCase))
        {
            TampilUmpan($"Akun {user.Username} terdaftar sebagai {user.Role}. Pilih peran {user.Role} di atas.", true);
            return;
        }

        _sibuk = true;
        TampilUmpan($"Masuk sebagai {user.Role} ({user.Username}). Memuat dasbor...", false);
        await Task.Delay(450);

        var window = Application.Current?.Windows.FirstOrDefault();
        if (window == null)
        {
            _sibuk = false;
            return;
        }
        window.Page = new ShellPage(_store, user, () => window.Page = new LoginPage(_store));
    }
}
