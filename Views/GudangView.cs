using SmkMart.Mobile.Pages;
using SmkMart.Mobile.Ui;
using SmkMart.Models;
using SmkMart.Services;

namespace SmkMart.Mobile.Views;

public class GudangView : PanelDasar
{
    private readonly DataStore _store;
    private readonly Pengguna _user;
    private readonly Segmen _segmen = new("Barang Masuk", "Barang Keluar");
    private readonly VerticalStackLayout _daftar = new() { Spacing = 8, Padding = new Thickness(14, 4, 14, 96) };

    public GudangView(DataStore store, Pengguna user)
    {
        _store = store;
        _user = user;

        _segmen.Berubah += _ => Segarkan();

        var tombol = new HorizontalStackLayout
        {
            Spacing = 8,
            Children =
            {
                M3.Tombol("+ Masuk", () => _ = Dlg.Buka(GudangForm.Masuk(_store, _user.Nama, Beritahu)), Gaya.Terisi, 44),
                M3.Tombol("+ Keluar", () => _ = Dlg.Buka(GudangForm.Keluar(_store, _user.Nama, Beritahu)), Gaya.Tonal, 44)
            }
        };

        var atas = new VerticalStackLayout
        {
            Spacing = 10,
            Padding = new Thickness(14, 8, 14, 6),
            Children = { _segmen, tombol }
        };

        Content = IsiDenganFab(atas, new ScrollView { Content = _daftar }, null);
    }

    public override void Segarkan()
    {
        _daftar.Children.Clear();

        if (_segmen.Indeks == 0)
        {
            foreach (var m in _store.SemuaMasuk().OrderByDescending(x => x.No))
            {
                var data = m;
                var kiri = new VerticalStackLayout
                {
                    Spacing = 2,
                    Children =
                    {
                        M3.Teks(m.Nama, 15, true),
                        M3.Teks($"{m.No} • {m.Tanggal} • {m.Kode}", 12, false, M3.OnSurfaceVariant),
                        M3.Teks($"Supplier: {m.Supplier} ({Fmt.Rupiah(m.HargaSupplier)}/unit)", 12, false, M3.OnSurfaceVariant),
                        M3.Teks($"Petugas: {m.Petugas}" + (m.Keterangan == "" ? "" : $" • {m.Keterangan}"), 12, false, M3.OnSurfaceVariant)
                    }
                };
                var kanan = M3.Pil($"+{m.Jumlah}", M3.PrimaryContainer, M3.OnPrimaryContainer, 14);
                kanan.VerticalOptions = LayoutOptions.Start;
                var kartu = KartuBaris(BarisDuaKolom(kiri, kanan));
                kartu.GestureRecognizers.Add(new TapGestureRecognizer
                {
                    Command = new Command(() => _ = Dlg.Buka(GudangForm.UbahMasuk(_store, data, Beritahu)))
                });
                _daftar.Children.Add(kartu);
            }
        }
        else
        {
            foreach (var k in _store.SemuaKeluar().OrderByDescending(x => x.No))
            {
                var data = k;
                var kiri = new VerticalStackLayout
                {
                    Spacing = 2,
                    Children =
                    {
                        M3.Teks(k.Nama, 15, true),
                        M3.Teks($"{k.No} • {k.Tanggal} • {k.Kode}", 12, false, M3.OnSurfaceVariant),
                        M3.Teks($"Jenis: {k.Jenis}", 12, false, M3.OnSurfaceVariant),
                        M3.Teks($"Petugas: {k.Petugas}" + (k.Keterangan == "" ? "" : $" • {k.Keterangan}"), 12, false, M3.OnSurfaceVariant)
                    }
                };
                var kanan = M3.Pil($"-{k.Jumlah}", M3.TertiaryContainer, M3.OnTertiaryContainer, 14);
                kanan.VerticalOptions = LayoutOptions.Start;
                var kartu = KartuBaris(BarisDuaKolom(kiri, kanan));
                kartu.GestureRecognizers.Add(new TapGestureRecognizer
                {
                    Command = new Command(() => _ = Dlg.Buka(GudangForm.UbahKeluar(_store, data, Beritahu)))
                });
                _daftar.Children.Add(kartu);
            }
        }

        if (_daftar.Children.Count == 0)
            _daftar.Children.Add(M3.Teks("Belum ada data.", 14, false, M3.OnSurfaceVariant, TextAlignment.Center));
        else
            _daftar.Children.Insert(0, M3.Teks("Ketuk satu data untuk mengubahnya.", 12, false, M3.OnSurfaceVariant));
    }
}
