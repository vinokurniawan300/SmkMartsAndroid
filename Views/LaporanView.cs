using SmkMart.Mobile.Ui;
using SmkMart.Services;

namespace SmkMart.Mobile.Views;

public class LaporanView : PanelDasar
{
    private readonly DataStore _store;
    private readonly string[] _jenis;
    private readonly Segmen _segJenis;
    private readonly Segmen _segPeriode = new("Semua", "Hari ini", "7 hari", "30 hari");
    private readonly VerticalStackLayout _isi = new() { Spacing = 10, Padding = new Thickness(14, 6, 14, 24) };

    public LaporanView(DataStore store, bool penjualan, bool stok)
    {
        _store = store;

        var daftar = new List<string>();
        if (penjualan)
        {
            daftar.Add("Penjualan");
            daftar.Add("Laba/Rugi");
        }
        if (stok) daftar.Add("Stok");
        _jenis = daftar.ToArray();

        _segJenis = new Segmen(_jenis);
        _segJenis.Berubah += _ => Segarkan();
        _segPeriode.Berubah += _ => Segarkan();

        var jenisGulir = new ScrollView
        {
            Orientation = ScrollOrientation.Horizontal,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Never,
            Content = _segJenis
        };
        var periodeGulir = new ScrollView
        {
            Orientation = ScrollOrientation.Horizontal,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Never,
            Content = _segPeriode
        };

        var atas = new VerticalStackLayout
        {
            Spacing = 8,
            Padding = new Thickness(14, 8, 14, 6),
            Children = { jenisGulir, periodeGulir }
        };

        Content = IsiDenganFab(atas, new ScrollView { Content = _isi }, null);
    }

    private (string? Awal, string? Akhir) Rentang()
    {
        var hariIni = DateTime.Today;
        return _segPeriode.Indeks switch
        {
            1 => (Fmt.Tanggal(hariIni), Fmt.Tanggal(hariIni)),
            2 => (Fmt.Tanggal(hariIni.AddDays(-6)), Fmt.Tanggal(hariIni)),
            3 => (Fmt.Tanggal(hariIni.AddDays(-29)), Fmt.Tanggal(hariIni)),
            _ => (null, null)
        };
    }

    private static View Kpi(string judul, string nilai, Color latar, Color warna)
    {
        var isi = new VerticalStackLayout
        {
            Spacing = 4,
            Children =
            {
                M3.Teks(judul, 11, true, warna),
                M3.Teks(nilai, 17, true, warna)
            }
        };
        return M3.Kartu(isi, latar, 24, 14);
    }

    private static Grid Baris2(View kiri, View kanan)
    {
        var g = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 10
        };
        Grid.SetColumn(kiri, 0);
        Grid.SetColumn(kanan, 1);
        g.Children.Add(kiri);
        g.Children.Add(kanan);
        return g;
    }

    private static View Judul(string teks) =>
        new Label
        {
            Text = teks,
            FontSize = 15,
            FontAttributes = FontAttributes.Bold,
            TextColor = M3.OnSurface,
            Margin = new Thickness(4, 8, 0, 0)
        };

    private static View Kosong(string teks) =>
        M3.Teks(teks, 14, false, M3.OnSurfaceVariant, TextAlignment.Center);

    public override void Segarkan()
    {
        _isi.Children.Clear();

        string jenis = _jenis[Math.Clamp(_segJenis.Indeks, 0, _jenis.Length - 1)];
        var (awal, akhir) = Rentang();

        if (jenis == "Penjualan") TampilPenjualan(awal, akhir);
        else if (jenis == "Laba/Rugi") TampilLaba(awal, akhir);
        else TampilStok();
    }

    private void TampilPenjualan(string? awal, string? akhir)
    {
        var lap = _store.BuatLaporanPenjualan(awal, akhir);

        _isi.Children.Add(Baris2(
            Kpi("TRANSAKSI", $"{lap.Daftar.Count}", M3.PrimaryContainer, M3.OnPrimaryContainer),
            Kpi("PENDAPATAN", Fmt.Rupiah(lap.TotalPendapatan), M3.TertiaryContainer, M3.OnTertiaryContainer)));

        _isi.Children.Add(Judul("Barang terlaris"));
        if (lap.Terlaris.Count == 0)
        {
            _isi.Children.Add(Kosong("Belum ada data penjualan."));
        }
        else
        {
            var kolom = new VerticalStackLayout { Spacing = 6 };
            int no = 1;
            foreach (var p in lap.Terlaris)
                kolom.Children.Add(BarisDuaKolom(
                    M3.Teks($"{no++}. {p.Key}", 14),
                    M3.Pil($"{p.Value} unit", M3.SecondaryContainer, M3.OnSecondaryContainer, 12)));
            _isi.Children.Add(M3.Kartu(kolom, M3.Putih, 20, 14));
        }

        _isi.Children.Add(Judul("Riwayat transaksi"));
        var urut = lap.Daftar
            .OrderByDescending(t => t.Tanggal, StringComparer.Ordinal)
            .ThenByDescending(t => t.No, StringComparer.Ordinal)
            .ToList();

        if (urut.Count == 0)
        {
            _isi.Children.Add(Kosong("Tidak ada transaksi pada periode ini."));
            return;
        }

        foreach (var t in urut)
        {
            var kiri = new VerticalStackLayout
            {
                Spacing = 2,
                Children =
                {
                    M3.Teks(t.No, 15, true),
                    M3.Teks($"{t.Tanggal} • {t.Kasir} • {lap.ItemPerTransaksi.GetValueOrDefault(t.No)} item", 12, false, M3.OnSurfaceVariant)
                }
            };
            var kanan = M3.Pil(Fmt.Rupiah(t.Total), M3.PrimaryContainer, M3.OnPrimaryContainer, 13);
            kanan.VerticalOptions = LayoutOptions.Center;
            _isi.Children.Add(KartuBaris(BarisDuaKolom(kiri, kanan)));
        }
    }

    private void TampilLaba(string? awal, string? akhir)
    {
        var lap = _store.BuatLaporanLaba(awal, akhir);
        bool untung = lap.Laba >= 0;
        bool bersihUntung = lap.LabaBersih >= 0;

        _isi.Children.Add(Baris2(
            Kpi("PENDAPATAN", Fmt.Rupiah(lap.Pendapatan), M3.PrimaryContainer, M3.OnPrimaryContainer),
            Kpi("MODAL BARANG", Fmt.Rupiah(lap.Modal), M3.SecondaryContainer, M3.OnSecondaryContainer)));

        _isi.Children.Add(Baris2(
            Kpi(untung ? "LABA KOTOR" : "RUGI KOTOR", Fmt.Rupiah(lap.Laba),
                untung ? M3.AmanContainer : M3.ErrorContainer, untung ? M3.OnPrimaryContainer : M3.Error),
            Kpi("PEMBELIAN STOK", Fmt.Rupiah(lap.Pembelian), M3.TertiaryContainer, M3.OnTertiaryContainer)));

        _isi.Children.Add(Kpi(bersihUntung ? "LABA BERSIH" : "RUGI BERSIH", Fmt.Rupiah(lap.LabaBersih),
            bersihUntung ? M3.AmanContainer : M3.ErrorContainer, bersihUntung ? M3.OnPrimaryContainer : M3.Error));

        _isi.Children.Add(Judul("Rincian per barang terjual"));
        if (lap.Baris.Count == 0)
        {
            _isi.Children.Add(Kosong("Tidak ada penjualan pada periode ini."));
            return;
        }

        foreach (var b in lap.Baris.OrderByDescending(x => x.Tanggal, StringComparer.Ordinal).ThenByDescending(x => x.No, StringComparer.Ordinal))
        {
            var kiri = new VerticalStackLayout
            {
                Spacing = 2,
                Children =
                {
                    M3.Teks($"{b.Nama} × {b.Jumlah}", 15, true),
                    M3.Teks($"{b.No} • {b.Tanggal}", 12, false, M3.OnSurfaceVariant),
                    M3.Teks($"Jual {Fmt.Rupiah(b.Pendapatan)} • Modal {Fmt.Rupiah(b.Modal)}", 12, false, M3.OnSurfaceVariant)
                }
            };
            bool plus = b.Laba >= 0;
            var kanan = M3.Pil((plus ? "+" : "") + Fmt.Rupiah(b.Laba),
                plus ? M3.AmanContainer : M3.ErrorContainer, plus ? M3.OnPrimaryContainer : M3.Error, 13);
            kanan.VerticalOptions = LayoutOptions.Center;
            _isi.Children.Add(KartuBaris(BarisDuaKolom(kiri, kanan)));
        }
    }

    private void TampilStok()
    {
        var r = _store.Ringkasan();

        _isi.Children.Add(Baris2(
            Kpi("BARANG MASUK", $"{r.TotalMasuk} unit", M3.PrimaryContainer, M3.OnPrimaryContainer),
            Kpi("BARANG KELUAR", $"{r.TotalKeluar} unit", M3.TertiaryContainer, M3.OnTertiaryContainer)));
        _isi.Children.Add(Baris2(
            Kpi("TERJUAL", $"{r.TotalTerjual} unit", M3.SecondaryContainer, M3.OnSecondaryContainer),
            Kpi("STOK MENIPIS", $"{r.JumlahMenipis} barang",
                r.JumlahMenipis > 0 ? M3.ErrorContainer : M3.AmanContainer,
                r.JumlahMenipis > 0 ? M3.Error : M3.OnPrimaryContainer)));

        _isi.Children.Add(Judul("Barang yang stoknya menipis"));
        var menipis = _store.StokMenipis();
        if (menipis.Count == 0)
        {
            _isi.Children.Add(Kosong("Semua stok masih aman."));
            return;
        }

        foreach (var b in menipis)
        {
            var kiri = new VerticalStackLayout
            {
                Spacing = 2,
                Children =
                {
                    M3.Teks(b.Nama, 15, true, M3.Error),
                    M3.Teks($"{b.Kode} • minimum {b.StokMin}", 12, false, M3.OnSurfaceVariant)
                }
            };
            var kanan = M3.Pil($"stok {b.Stok}", M3.ErrorContainer, M3.Error, 13);
            kanan.VerticalOptions = LayoutOptions.Center;
            _isi.Children.Add(KartuBaris(BarisDuaKolom(kiri, kanan), M3.Putih));
        }
    }
}
