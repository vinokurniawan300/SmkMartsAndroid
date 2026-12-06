using SmkMart.Mobile.Pages;
using SmkMart.Mobile.Ui;
using SmkMart.Models;
using SmkMart.Services;

namespace SmkMart.Mobile.Views;

public class BarangView : PanelDasar
{
    private readonly DataStore _store;
    private readonly bool _bisaUbah;
    private readonly Kolom _cari = new("Cari barang", "Kode, nama, atau kategori");
    private readonly Pilihan<string> _urut = new("Urutkan");
    private readonly VerticalStackLayout _daftar = new() { Spacing = 8, Padding = new Thickness(14, 4, 14, 96) };

    public BarangView(DataStore store, bool bisaUbah)
    {
        _store = store;
        _bisaUbah = bisaUbah;

        _urut.Isikan(new[]
        {
            "Nama (A-Z)", "Harga jual (termurah)", "Harga jual (termahal)",
            "Stok (paling sedikit)", "Stok (paling banyak)"
        }, s => s);
        _urut.Berubah += Segarkan;
        _cari.Isi.TextChanged += (s, e) => Segarkan();

        var atas = new VerticalStackLayout
        {
            Spacing = 8,
            Padding = new Thickness(14, 6, 14, 4),
            Children = { _cari, _urut }
        };

        Button? fab = null;
        if (bisaUbah) fab = Fab("+ Tambah Barang", Tambah);

        Content = IsiDenganFab(atas, new ScrollView { Content = _daftar }, fab);
    }

    public override void Segarkan()
    {
        IEnumerable<Barang> q = _store.SemuaBarang();

        var kata = _cari.Teks.Trim();
        if (kata != "")
        {
            q = q.Where(b => b.Kode.Contains(kata, StringComparison.OrdinalIgnoreCase)
                          || b.Nama.Contains(kata, StringComparison.OrdinalIgnoreCase)
                          || b.Kategori.Contains(kata, StringComparison.OrdinalIgnoreCase));
        }

        q = _urut.Indeks switch
        {
            1 => q.OrderBy(b => b.HargaJual),
            2 => q.OrderByDescending(b => b.HargaJual),
            3 => q.OrderBy(b => b.Stok),
            4 => q.OrderByDescending(b => b.Stok),
            _ => q.OrderBy(b => b.Nama, StringComparer.OrdinalIgnoreCase)
        };

        _daftar.Children.Clear();
        foreach (var b in q)
        {
            var barang = b;
            bool menipis = b.Stok <= b.StokMin;

            var kiri = new VerticalStackLayout
            {
                Spacing = 2,
                Children =
                {
                    M3.Teks(b.Nama, 16, true, menipis ? M3.Error : M3.OnSurface),
                    M3.Teks($"{b.Kode} • {b.Kategori}", 12, false, M3.OnSurfaceVariant),
                    M3.Teks($"Beli {Fmt.Rupiah(b.HargaBeli)}  •  Min {b.StokMin}", 12, false, M3.OnSurfaceVariant)
                }
            };
            var chipStok = M3.Pil($"Stok {b.Stok}", menipis ? M3.ErrorContainer : M3.SecondaryContainer,
                menipis ? M3.Error : M3.OnSecondaryContainer, 11);
            chipStok.HorizontalOptions = LayoutOptions.End;
            var kanan = new VerticalStackLayout
            {
                Spacing = 4,
                HorizontalOptions = LayoutOptions.End,
                Children =
                {
                    M3.Teks(Fmt.Rupiah(b.HargaJual), 15, true, M3.Primary, TextAlignment.End),
                    chipStok
                }
            };

            var kartu = KartuBaris(BarisDuaKolom(kiri, kanan), menipis ? M3.ErrorContainer : M3.Putih);
            if (_bisaUbah)
            {
                kartu.GestureRecognizers.Add(new TapGestureRecognizer
                {
                    Command = new Command(async () => await Aksi(barang))
                });
            }
            _daftar.Children.Add(kartu);
        }

        if (_daftar.Children.Count == 0)
            _daftar.Children.Add(M3.Teks("Barang tidak ditemukan.", 14, false, M3.OnSurfaceVariant, TextAlignment.Center));
    }

    private async Task Aksi(Barang b)
    {
        var pilih = await Dlg.Pilih(b.Nama, "Ubah", "Hapus");
        if (pilih == "Ubah")
            await Dlg.Buka(BarangForm.Buat(_store, b, _ => Beritahu()));
        else if (pilih == "Hapus")
        {
            if (!await Dlg.Konfirmasi($"Yakin menghapus '{b.Nama}'?")) return;
            if (Dlg.Coba(() => _store.HapusBarang(b.Kode))) Beritahu();
        }
    }

    private void Tambah() => _ = Dlg.Buka(BarangForm.Buat(_store, null, _ => Beritahu()));
}
