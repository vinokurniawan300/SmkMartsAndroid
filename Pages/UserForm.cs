using SmkMart.Mobile.Ui;
using SmkMart.Models;
using SmkMart.Services;

namespace SmkMart.Mobile.Pages;

public static class UserForm
{
    public static Page Buat(DataStore store, Pengguna? ubah, Action selesai)
    {
        var username = new Kolom("Username", bacaSaja: ubah != null) { Teks = ubah?.Username ?? "" };
        var password = new Kolom("Password", ubah == null ? "Password" : "(kosongkan jika tidak diubah)", sandi: true);
        var nama = new Kolom("Nama lengkap") { Teks = ubah?.Nama ?? "" };
        var role = new Pilihan<string>("Role");
        role.Isikan(Peran.Semua, s => s, ubah == null ? Array.IndexOf(Peran.Semua, Peran.Kasir) : Array.IndexOf(Peran.Semua, ubah.Role));
        role.Isi.IsEnabled = ubah == null;

        var tampil = new Switch { IsToggled = false, OnColor = M3.Primary };
        tampil.Toggled += (s, e) => password.Isi.IsPassword = !e.Value;
        var barisTampil = new HorizontalStackLayout
        {
            Spacing = 10,
            Children = { tampil, M3.Teks("Tampilkan password", 14, false, M3.OnSurfaceVariant) }
        };

        return new FormPage(
            ubah == null ? "Tambah Pengguna" : "Ubah Pengguna",
            new View[] { username, password, barisTampil, nama, role },
            () => Dlg.Coba(() =>
            {
                if (ubah == null)
                    store.TambahPengguna(username.Teks, password.Teks, nama.Teks, role.Terpilih ?? "");
                else
                    store.UbahPengguna(ubah.Username, nama.Teks, password.Teks);
            }),
            selesai: selesai);
    }
}
