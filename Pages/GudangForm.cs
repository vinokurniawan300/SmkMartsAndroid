using SmkMart.Mobile.Ui;
using SmkMart.Models;
using SmkMart.Services;

namespace SmkMart.Mobile.Pages;

public static class GudangForm
{
    public static readonly string[] JenisKeluar = { "Barang Rusak", "Retur ke Supplier", "Lainnya" };

    public static Page Masuk(DataStore store, string petugas, Action selesai)
    {
        string? kodeBaru = null;

        var barang = new Pilihan<Barang>("Barang");
        var jumlah = Kolom.Bilangan("Jumlah masuk", 1);
        var harga = Kolom.Bilangan("Harga dari supplier (Rp)");
        var tanggal = new KolomTanggal("Tanggal masuk");
        var supplier = new Kolom("Supplier");
        var ket = new Kolom("Keterangan");

        void PilihanBerubah()
        {
            if (barang.Terpilih is not Barang b) return;
            harga.Angka = b.HargaBeli;
            if (kodeBaru != null && b.Kode == kodeBaru)
            {
                jumlah.Angka = Math.Max(1, b.Stok);
                jumlah.Isi.IsEnabled = false;
            }
            else
            {
                jumlah.Isi.IsEnabled = true;
            }
        }

        void Muat(string? pilihKode)
        {
            var data = store.SemuaBarang().OrderBy(x => x.Kode, StringComparer.OrdinalIgnoreCase).ToList();
            int idx = pilihKode == null ? 0 : Math.Max(0, data.FindIndex(x => x.Kode == pilihKode));
            barang.Isikan(data, x => x.ToString(), idx);
            PilihanBerubah();
        }

        barang.Berubah += PilihanBerubah;
        Muat(null);

        var tombolBaru = M3.Tombol("+ Daftarkan barang baru", () =>
        {
            _ = Dlg.Buka(BarangForm.Buat(store, null, hasil =>
            {
                if (hasil == null) return;
                selesai();
                if (hasil.Stok <= 0)
                {
                    kodeBaru = null;
                    Muat(hasil.Kode);
                    _ = Dlg.Info($"Barang '{hasil.Nama}' tersimpan dengan stok awal 0, tidak ada barang masuk yang perlu dicatat.");
                    return;
                }
                kodeBaru = hasil.Kode;
                Muat(hasil.Kode);
            }));
        }, Gaya.Tonal);

        return new FormPage(
            "Catat Barang Masuk",
            new View[] { barang, tombolBaru, jumlah, harga, tanggal, supplier, ket },
            () =>
            {
                if (barang.Terpilih is not Barang b)
                {
                    _ = Dlg.Peringatan("Pilih barang terlebih dahulu.");
                    return false;
                }
                bool tambahStok = b.Kode != kodeBaru;
                return Dlg.Coba(() => store.CatatMasuk(b.Kode, jumlah.Angka, tanggal.Teks,
                    supplier.Teks, petugas, ket.Teks, tambahStok, harga.Angka));
            },
            selesai: selesai);
    }

    public static Page Keluar(DataStore store, string petugas, Action selesai)
    {
        var barang = new Pilihan<Barang>("Barang");
        var info = M3.Teks("", 13, true, M3.Primary);
        var jumlah = Kolom.Bilangan("Jumlah keluar", 1);
        var jenis = new Pilihan<string>("Jenis");
        var tanggal = new KolomTanggal("Tanggal keluar");
        var ket = new Kolom("Keterangan");

        jenis.Isikan(JenisKeluar, s => s);
        barang.Berubah += () =>
        {
            if (barang.Terpilih is Barang b) info.Text = "Stok saat ini: " + b.Stok;
        };
        barang.Isikan(store.SemuaBarang().OrderBy(x => x.Kode, StringComparer.OrdinalIgnoreCase).ToList(), x => x.ToString());

        return new FormPage(
            "Catat Barang Keluar",
            new View[] { barang, info, jumlah, jenis, tanggal, ket },
            () =>
            {
                if (barang.Terpilih is not Barang b)
                {
                    _ = Dlg.Peringatan("Pilih barang terlebih dahulu.");
                    return false;
                }
                return Dlg.Coba(() => store.CatatKeluar(b.Kode, jumlah.Angka, jenis.Terpilih ?? "Lainnya",
                    tanggal.Teks, petugas, ket.Teks));
            },
            selesai: selesai);
    }

    public static Page UbahMasuk(DataStore store, BarangMasuk data, Action selesai)
    {
        var jumlah = Kolom.Bilangan("Jumlah masuk", data.Jumlah);
        var harga = Kolom.Bilangan("Harga dari supplier (Rp)", data.HargaSupplier);
        var tanggal = new KolomTanggal("Tanggal masuk");
        if (DateTime.TryParse(data.Tanggal, out var tgl)) tanggal.Nilai = tgl;
        var supplier = new Kolom("Supplier") { Teks = data.Supplier };
        var ket = new Kolom("Keterangan") { Teks = data.Keterangan };

        return new FormPage(
            "Ubah Barang Masuk",
            new View[]
            {
                M3.Teks($"{data.No} • {data.Kode} - {data.Nama}", 14, true, M3.Primary),
                jumlah, harga, tanggal, supplier, ket
            },
            () => Dlg.Coba(() => store.UbahMasuk(data.No, jumlah.Angka, tanggal.Teks, supplier.Teks, ket.Teks, harga.Angka)),
            selesai: selesai);
    }

    public static Page UbahKeluar(DataStore store, BarangKeluar data, Action selesai)
    {
        int stok = store.CariBarang(data.Kode)?.Stok ?? 0;
        var jumlah = Kolom.Bilangan("Jumlah keluar", data.Jumlah);
        var jenis = new Pilihan<string>("Jenis");
        int idx = Array.IndexOf(JenisKeluar, data.Jenis);
        jenis.Isikan(JenisKeluar, s => s, idx >= 0 ? idx : JenisKeluar.Length - 1);
        var tanggal = new KolomTanggal("Tanggal keluar");
        if (DateTime.TryParse(data.Tanggal, out var tgl)) tanggal.Nilai = tgl;
        var ket = new Kolom("Keterangan") { Teks = data.Keterangan };

        return new FormPage(
            "Ubah Barang Keluar",
            new View[]
            {
                M3.Teks($"{data.No} • {data.Kode} - {data.Nama}", 14, true, M3.Primary),
                M3.Teks("Stok saat ini: " + stok, 13, false, M3.OnSurfaceVariant),
                jumlah, jenis, tanggal, ket
            },
            () => Dlg.Coba(() => store.UbahKeluar(data.No, jumlah.Angka, jenis.Terpilih ?? "Lainnya", tanggal.Teks, ket.Teks)),
            selesai: selesai);
    }
}
