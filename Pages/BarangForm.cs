using SmkMart.Mobile.Ui;
using SmkMart.Models;
using SmkMart.Services;

namespace SmkMart.Mobile.Pages;

public static class BarangForm
{
    public static Page Buat(DataStore store, Barang? ubah, Action<Barang?> selesai)
    {
        Barang? hasil = null;

        var kode = new Kolom("Kode", bacaSaja: true) { Teks = ubah?.Kode ?? store.BuatKode() };
        var nama = new Kolom("Nama barang") { Teks = ubah?.Nama ?? "" };
        var kategori = new Kolom("Kategori") { Teks = ubah?.Kategori ?? "" };
        var beli = Kolom.Bilangan("Harga beli (Rp)", ubah?.HargaBeli ?? 0);
        var jual = Kolom.Bilangan("Harga jual (Rp)", ubah?.HargaJual ?? 0);
        var stok = new Kolom(ubah == null ? "Stok awal" : "Stok saat ini (ubah lewat menu Gudang)",
            "0", Keyboard.Numeric, bacaSaja: ubah != null) { Angka = ubah?.Stok ?? 0 };
        var stokMin = Kolom.Bilangan("Stok minimum", ubah?.StokMin ?? 0);

        return new FormPage(
            ubah == null ? "Tambah Barang" : "Ubah Barang",
            new View[] { kode, nama, kategori, beli, jual, stok, stokMin },
            () => Dlg.Coba(() =>
            {
                if (ubah == null)
                    hasil = store.TambahBarang(nama.Teks, kategori.Teks, beli.Angka, jual.Angka, stok.Angka, stokMin.Angka);
                else
                    store.UbahBarang(ubah.Kode, nama.Teks, kategori.Teks, beli.Angka, jual.Angka, stokMin.Angka);
            }),
            selesai: () => selesai(hasil));
    }
}
