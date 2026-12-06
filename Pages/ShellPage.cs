using Microsoft.Maui.Controls.Shapes;
using SmkMart.Mobile.Ui;
using SmkMart.Mobile.Views;
using SmkMart.Models;
using SmkMart.Services;

namespace SmkMart.Mobile.Pages;

public class ShellPage : ContentPage
{
    private readonly DataStore _store;
    private readonly Pengguna _user;
    private readonly Action _keluar;
    private readonly List<(string Judul, string Ikon, PanelDasar Panel)> _tab = new();
    private readonly ContentView _isi = new();
    private readonly Grid _nav = new() { ColumnSpacing = 4 };
    private readonly Border _banner;
    private readonly Label _teksBanner = M3.Teks("", 13, true);
    private int _aktif = -1;

    public ShellPage(DataStore store, Pengguna user, Action keluar)
    {
        _store = store;
        _user = user;
        _keluar = keluar;
        BackgroundColor = M3.Latar;
        SafeAreaEdges = SafeAreaEdges.Container;

        BuatTab();

        _banner = M3.Kartu(_teksBanner, M3.AmanContainer, 20, 12);
        _banner.Margin = new Thickness(14, 6, 14, 6);
        _banner.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(LihatStokMenipis) });

        var grid = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Star),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto)
            }
        };

        var header = BuatHeader();
        var bar = BuatNav();
        Grid.SetRow(header, 0);
        Grid.SetRow(_isi, 1);
        Grid.SetRow(_banner, 2);
        Grid.SetRow(bar, 3);
        grid.Children.Add(header);
        grid.Children.Add(_isi);
        grid.Children.Add(_banner);
        grid.Children.Add(bar);
        Content = grid;

        SegarkanSemua();
        PilihTab(0);
    }

    private void BuatTab()
    {
        switch (_user.Role)
        {
            case Peran.Admin:
                TambahTab("Jual", "🛒", new PenjualanView(_store, _user));
                TambahTab("Barang", "📦", new BarangView(_store, bisaUbah: true));
                TambahTab("Gudang", "🏭", new GudangView(_store, _user));
                TambahTab("Laporan", "📊", new LaporanView(_store, penjualan: true, stok: true));
                TambahTab("Pengguna", "👥", new PenggunaView(_store, _user));
                break;
            case Peran.Kasir:
                TambahTab("Jual", "🛒", new PenjualanView(_store, _user));
                TambahTab("Barang", "📦", new BarangView(_store, bisaUbah: false));
                break;
            case Peran.Gudang:
                TambahTab("Gudang", "🏭", new GudangView(_store, _user));
                TambahTab("Barang", "📦", new BarangView(_store, bisaUbah: false));
                TambahTab("Laporan", "📊", new LaporanView(_store, penjualan: false, stok: true));
                break;
        }
    }

    private void TambahTab(string judul, string ikon, PanelDasar panel)
    {
        _tab.Add((judul, ikon, panel));
        panel.DataBerubah += SegarkanSemua;
    }

    private View BuatHeader()
    {
        var kiri = new VerticalStackLayout
        {
            Spacing = 0,
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                M3.Teks("SMK MART", 22, true, Colors.White),
                M3.Teks($"{_user.Nama} • {_user.Role}", 12, false, M3.OnPrimarySoft)
            }
        };

        var menu = new Button
        {
            Text = "⋮",
            FontSize = 22,
            FontAttributes = FontAttributes.Bold,
            WidthRequest = 46,
            HeightRequest = 46,
            Padding = 0,
            CornerRadius = 23,
            BackgroundColor = M3.SecondaryContainer,
            TextColor = M3.OnSecondaryContainer,
            VerticalOptions = LayoutOptions.Center
        };
        menu.Clicked += async (s, e) => await Menu();

        var isi = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            }
        };
        Grid.SetColumn(kiri, 0);
        Grid.SetColumn(menu, 1);
        isi.Children.Add(kiri);
        isi.Children.Add(menu);

        var kartu = M3.Kartu(isi, M3.Primary, 32, 18);
        kartu.Padding = new Thickness(24, 14, 16, 14);
        kartu.Margin = new Thickness(14, 10, 14, 4);
        return kartu;
    }

    private async Task Menu()
    {
        var pilih = await Dlg.Pilih("Menu", "Stok Menipis", "Keluar Akun");
        if (pilih == "Stok Menipis") LihatStokMenipis();
        else if (pilih == "Keluar Akun") _keluar();
    }

    private View BuatNav()
    {
        for (int i = 0; i < _tab.Count; i++)
            _nav.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

        var kartu = M3.Kartu(_nav, M3.Putih, 32, 8);
        kartu.Margin = new Thickness(14, 2, 14, 10);
        return kartu;
    }

    private void PilihTab(int indeks)
    {
        if (indeks < 0 || indeks >= _tab.Count) return;
        _aktif = indeks;
        _isi.Content = _tab[indeks].Panel;
        _tab[indeks].Panel.Segarkan();
        GambarNav();
    }

    private void GambarNav()
    {
        _nav.Children.Clear();
        for (int i = 0; i < _tab.Count; i++)
        {
            int idx = i;
            bool aktif = i == _aktif;

            var ikon = new Border
            {
                BackgroundColor = aktif ? M3.PrimaryContainer : Colors.Transparent,
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(16) },
                HeightRequest = 32,
                WidthRequest = aktif ? 64 : 48,
                HorizontalOptions = LayoutOptions.Center,
                Content = new Label
                {
                    Text = _tab[i].Ikon,
                    FontSize = 17,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center
                }
            };

            var item = new VerticalStackLayout
            {
                Spacing = 2,
                HorizontalOptions = LayoutOptions.Fill,
                Children =
                {
                    ikon,
                    M3.Teks(_tab[i].Judul, 11, aktif, aktif ? M3.OnPrimaryContainer : M3.OnSurfaceVariant,
                        TextAlignment.Center)
                }
            };
            item.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => PilihTab(idx)) });
            Grid.SetColumn(item, i);
            _nav.Children.Add(item);
        }
    }

    private void SegarkanSemua()
    {
        foreach (var t in _tab) t.Panel.Segarkan();
        PerbaruiBanner();
    }

    private void PerbaruiBanner()
    {
        int n = _store.StokMenipis().Count;
        if (n == 0)
        {
            _banner.BackgroundColor = M3.AmanContainer;
            _teksBanner.TextColor = M3.OnPrimaryContainer;
            _teksBanner.Text = "Semua stok barang dalam kondisi aman.";
        }
        else
        {
            _banner.BackgroundColor = M3.ErrorContainer;
            _teksBanner.TextColor = M3.Error;
            _teksBanner.Text = $"Peringatan: {n} jenis barang stoknya hampir habis. Ketuk untuk melihat.";
        }
    }

    private void LihatStokMenipis()
    {
        var daftar = _store.StokMenipis();
        if (daftar.Count == 0)
        {
            _ = Dlg.Info("Semua stok barang dalam kondisi aman.");
            return;
        }
        _ = Dlg.Buka(new StokMenipisPage(daftar));
    }
}
