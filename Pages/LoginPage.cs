using SmkMart.Mobile.Ui;
using SmkMart.Services;

namespace SmkMart.Mobile.Pages;

public class LoginPage : ContentPage
{
    private readonly DataStore _store;
    private readonly Kolom _username = new("Username", "Masukkan username");
    private readonly Kolom _password = new("Password", "Masukkan password", sandi: true);
    private readonly Label _galat = M3.Teks("", 13, true, M3.Error);

    public LoginPage(DataStore store)
    {
        _store = store;
        BackgroundColor = M3.Latar;
        SafeAreaEdges = SafeAreaEdges.Container;

        var hero = M3.Kartu(
            new VerticalStackLayout
            {
                Spacing = 4,
                HorizontalOptions = LayoutOptions.Center,
                Children =
                {
                    M3.Kartu(M3.Teks("SM", 26, true, M3.OnTertiaryContainer, TextAlignment.Center),
                        M3.TertiaryContainer, 28, 18),
                    M3.Teks("SMK MART", 30, true, Colors.White, TextAlignment.Center),
                    M3.Teks("Sistem Informasi Kasir & Gudang", 13, false, M3.OnPrimarySoft, TextAlignment.Center)
                }
            },
            M3.Primary, 36, 28);
        hero.Margin = new Thickness(0, 24, 0, 0);

        var form = M3.Kartu(
            new VerticalStackLayout
            {
                Spacing = 14,
                Children =
                {
                    M3.Teks("Masuk", 22, true, M3.OnPrimaryContainer),
                    _username,
                    _password,
                    _galat,
                    M3.Tombol("Masuk", Masuk, Gaya.Terisi, 52)
                }
            },
            M3.Putih, 32, 22);

        _password.Isi.Completed += (s, e) => Masuk();

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(20, 8, 20, 24),
                Spacing = 18,
                Children = { hero, form }
            }
        };
    }

    private void Masuk()
    {
        var u = _store.Login(_username.Teks, _password.Teks);
        if (u == null)
        {
            _galat.Text = "Username atau password salah!";
            _password.Teks = "";
            _password.Isi.Focus();
            return;
        }

        var window = Application.Current?.Windows.FirstOrDefault();
        if (window == null) return;
        window.Page = new ShellPage(_store, u, () => window.Page = new LoginPage(_store));
    }
}
