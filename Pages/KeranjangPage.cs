using SmkMart.Mobile.Ui;
using SmkMart.Models;
using SmkMart.Services;

namespace SmkMart.Mobile.Pages;

public class KeranjangPage : ContentPage
{
    private readonly DataStore _store;
    private readonly Pengguna _user;
    private readonly List<ItemKeranjang> _keranjang;
    private readonly Action _berubah;
    private readonly Action _selesai;
    private readonly VerticalStackLayout _daftar = new() { Spacing = 8, Padding = new Thickness(14, 4, 14, 8) };
    private readonly KolomTanggal _tanggal = new("Tanggal transaksi");
    private readonly Kolom _bayar = Kolom.Bilangan("Uang dibayar (Rp)");
    private readonly Label _total = M3.Teks("Rp0", 26, true, M3.OnTertiaryContainer);
    private readonly Label _kembali = M3.Teks("Rp0", 16, true);

    public KeranjangPage(DataStore store, Pengguna user, List<ItemKeranjang> keranjang, Action berubah, Action selesai)
    {
        _store = store;
        _user = user;
        _keranjang = keranjang;
        _berubah = berubah;
        _selesai = selesai;

        BackgroundColor = M3.Latar;
        SafeAreaEdges = SafeAreaEdges.Container;

        _bayar.Isi.TextChanged += (s, e) => HitungKembalian();

        var judul = M3.Kartu(M3.Teks("Keranjang Belanja", 22, true, M3.OnPrimaryContainer), M3.PrimaryContainer, 32, 22);
        judul.Margin = new Thickness(14, 10, 14, 6);

        var ringkasan = M3.Kartu(
            new VerticalStackLayout
            {
                Spacing = 10,
                Children =
                {
                    M3.Teks("TOTAL", 12, true, M3.OnTertiaryContainer),
                    _total,
                    _tanggal,
                    _bayar,
                    new HorizontalStackLayout
                    {
                        Spacing = 8,
                        Children = { M3.Teks("Kembalian:", 14, false, M3.OnTertiaryContainer), _kembali }
                    },
                    new HorizontalStackLayout
                    {
                        Spacing = 8,
                        HorizontalOptions = LayoutOptions.End,
                        Children =
                        {
                            M3.Tombol("Kosongkan", async () => await Kosongkan(), Gaya.Teks),
                            M3.Tombol("Tutup", () => _ = Dlg.Tutup(), Gaya.Tonal),
                            M3.Tombol("Proses", () => _ = Proses(), Gaya.Terisi)
                        }
                    }
                }
            },
            M3.TertiaryContainer, 32, 20);
        ringkasan.Margin = new Thickness(14, 6, 14, 14);

        var grid = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Star),
                new RowDefinition(GridLength.Auto)
            }
        };
        var scroll = new ScrollView { Content = _daftar };
        Grid.SetRow(judul, 0);
        Grid.SetRow(scroll, 1);
        Grid.SetRow(ringkasan, 2);
        grid.Children.Add(judul);
        grid.Children.Add(scroll);
        grid.Children.Add(ringkasan);
        Content = grid;

        Muat();
    }

    private void Muat()
    {
        _daftar.Children.Clear();
        foreach (var item in _keranjang.ToList())
        {
            var it = item;
            var kiri = new VerticalStackLayout
            {
                Spacing = 2,
                Children =
                {
                    M3.Teks(it.Nama, 15, true),
                    M3.Teks($"{it.Qty} x {Fmt.Rupiah(it.Harga)}", 12, false, M3.OnSurfaceVariant)
                }
            };
            var hapus = new Button
            {
                Text = "✕",
                WidthRequest = 40,
                HeightRequest = 40,
                CornerRadius = 20,
                Padding = 0,
                BackgroundColor = M3.ErrorContainer,
                TextColor = M3.Error,
                VerticalOptions = LayoutOptions.Center
            };
            hapus.Clicked += (s, e) =>
            {
                _keranjang.Remove(it);
                Muat();
                _berubah();
            };
            var kanan = new HorizontalStackLayout
            {
                Spacing = 10,
                VerticalOptions = LayoutOptions.Center,
                Children =
                {
                    M3.Teks(Fmt.Rupiah(it.Subtotal), 15, true, M3.Primary),
                    hapus
                }
            };
            _daftar.Children.Add(M3.Kartu(M3.DuaKolom(kiri, kanan), M3.Putih, 20, 12));
        }

        if (_keranjang.Count == 0)
            _daftar.Children.Add(M3.Teks("Keranjang masih kosong.", 14, false, M3.OnSurfaceVariant, TextAlignment.Center));

        _total.Text = Fmt.Rupiah(_keranjang.Sum(i => i.Subtotal));
        HitungKembalian();
    }

    private void HitungKembalian()
    {
        int total = _keranjang.Sum(i => i.Subtotal);
        int bayar = _bayar.Angka;
        if (total == 0)
        {
            _kembali.Text = "Rp0";
            _kembali.TextColor = M3.OnSurface;
        }
        else if (bayar >= total)
        {
            _kembali.Text = Fmt.Rupiah(bayar - total);
            _kembali.TextColor = M3.Primary;
        }
        else
        {
            _kembali.Text = "Kurang " + Fmt.Rupiah(total - bayar);
            _kembali.TextColor = M3.Error;
        }
    }

    private async Task Kosongkan()
    {
        if (_keranjang.Count == 0) return;
        if (!await Dlg.Konfirmasi("Kosongkan seluruh keranjang?")) return;
        _keranjang.Clear();
        Muat();
        _berubah();
    }

    private async Task Proses()
    {
        if (_keranjang.Count == 0)
        {
            await Dlg.Peringatan("Keranjang masih kosong.");
            return;
        }

        var items = _keranjang.ToList();
        Transaksi? trx = null;
        bool ok = Dlg.Coba(() => trx = _store.ProsesPenjualan(_tanggal.Teks, _user.Nama, items, _bayar.Angka));
        if (!ok || trx == null) return;

        string struk = StrukBuilder.Buat(trx.No, trx.Tanggal, trx.Kasir, items, trx.Total, trx.Bayar, trx.Kembali);
        _keranjang.Clear();
        await Dlg.Tutup();
        _selesai();
        await Dlg.Buka(new StrukPage(struk, "Struk " + trx.No));
    }
}
