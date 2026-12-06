using SmkMart.Mobile.Pages;
using SmkMart.Mobile.Ui;
using SmkMart.Models;
using SmkMart.Services;

namespace SmkMart.Mobile.Views;

public class PenjualanView : PanelDasar
{
    private readonly DataStore _store;
    private readonly Pengguna _user;
    private readonly List<ItemKeranjang> _keranjang = new();
    private readonly Kolom _cari = new("Cari barang", "Kode, nama, atau kategori");
    private readonly VerticalStackLayout _daftar = new() { Spacing = 8, Padding = new Thickness(14, 4, 14, 96) };
    private readonly Button _fab;

    public PenjualanView(DataStore store, Pengguna user)
    {
        _store = store;
        _user = user;

        _cari.Margin = new Thickness(14, 6, 14, 4);
        _cari.Isi.TextChanged += (s, e) => MuatBarang();

        _fab = Fab("🛒 Keranjang kosong", BukaKeranjang);

        Content = IsiDenganFab(_cari, new ScrollView { Content = _daftar }, _fab);
        PerbaruiFab();
    }

    public override void Segarkan() => MuatBarang();

    private void MuatBarang()
    {
        IEnumerable<Barang> q = _store.SemuaBarang();
        var kata = _cari.Teks.Trim();
        if (kata != "")
        {
            q = q.Where(b => b.Kode.Contains(kata, StringComparison.OrdinalIgnoreCase)
                          || b.Nama.Contains(kata, StringComparison.OrdinalIgnoreCase)
                          || b.Kategori.Contains(kata, StringComparison.OrdinalIgnoreCase));
        }

        _daftar.Children.Clear();
        foreach (var b in q.OrderBy(x => x.Nama, StringComparer.OrdinalIgnoreCase))
        {
            string kode = b.Kode;
            bool menipis = b.Stok <= b.StokMin;

            var kiri = new VerticalStackLayout
            {
                Spacing = 2,
                Children =
                {
                    M3.Teks(b.Nama, 16, true, menipis ? M3.Error : M3.OnSurface),
                    M3.Teks($"{b.Kode} • {b.Kategori}", 12, false, M3.OnSurfaceVariant)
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
            kartu.GestureRecognizers.Add(new TapGestureRecognizer
            {
                Command = new Command(async () => await Tambah(kode))
            });
            _daftar.Children.Add(kartu);
        }

        if (_daftar.Children.Count == 0)
            _daftar.Children.Add(M3.Teks("Barang tidak ditemukan.", 14, false, M3.OnSurfaceVariant, TextAlignment.Center));
    }

    private async Task Tambah(string kode)
    {
        var b = _store.CariBarang(kode);
        if (b == null)
        {
            await Dlg.Peringatan("Barang tidak ditemukan.");
            MuatBarang();
            return;
        }

        var ada = _keranjang.FirstOrDefault(i => i.Kode == b.Kode);
        int tersedia = b.Stok - (ada?.Qty ?? 0);
        if (tersedia <= 0)
        {
            await Dlg.Peringatan($"Stok '{b.Nama}' tidak tersedia!");
            return;
        }

        var jawab = await Dlg.Isian(b.Nama, $"Jumlah dibeli (tersedia {tersedia}):");
        if (jawab == null) return;

        if (!int.TryParse(jawab.Trim(), out int qty) || qty < 1)
        {
            await Dlg.Peringatan("Jumlah beli minimal 1.");
            return;
        }
        if (qty > tersedia)
        {
            await Dlg.Peringatan($"Stok tidak mencukupi! Stok tersedia hanya {tersedia}.");
            return;
        }

        if (ada == null)
            _keranjang.Add(new ItemKeranjang { Kode = b.Kode, Nama = b.Nama, Qty = qty, Harga = b.HargaJual });
        else
            ada.Qty += qty;

        PerbaruiFab();
    }

    private void PerbaruiFab()
    {
        int n = _keranjang.Sum(i => i.Qty);
        int total = _keranjang.Sum(i => i.Subtotal);
        _fab.Text = n == 0 ? "🛒 Keranjang kosong" : $"🛒 {n} item • {Fmt.Rupiah(total)}";
    }

    private void BukaKeranjang()
    {
        _ = Dlg.Buka(new KeranjangPage(_store, _user, _keranjang, PerbaruiFab, () =>
        {
            PerbaruiFab();
            Beritahu();
        }));
    }
}
