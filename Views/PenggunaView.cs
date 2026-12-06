using SmkMart.Mobile.Pages;
using SmkMart.Mobile.Ui;
using SmkMart.Models;
using SmkMart.Services;

namespace SmkMart.Mobile.Views;

public class PenggunaView : PanelDasar
{
    private readonly DataStore _store;
    private readonly Pengguna _user;
    private readonly VerticalStackLayout _daftar = new() { Spacing = 8, Padding = new Thickness(14, 8, 14, 96) };

    public PenggunaView(DataStore store, Pengguna user)
    {
        _store = store;
        _user = user;

        var fab = Fab("+ Tambah Pengguna", () => _ = Dlg.Buka(UserForm.Buat(_store, null, Beritahu)));
        Content = IsiDenganFab(new BoxView { HeightRequest = 0, Color = Colors.Transparent },
            new ScrollView { Content = _daftar }, fab);
    }

    public override void Segarkan()
    {
        _daftar.Children.Clear();
        foreach (var p in _store.SemuaPengguna())
        {
            var u = p;
            var kiri = new VerticalStackLayout
            {
                Spacing = 2,
                Children =
                {
                    M3.Teks(p.Nama, 16, true),
                    M3.Teks(p.Username, 12, false, M3.OnSurfaceVariant)
                }
            };
            var kanan = M3.Pil(p.Role, M3.SecondaryContainer, M3.OnSecondaryContainer, 12);
            kanan.VerticalOptions = LayoutOptions.Center;
            var kartu = KartuBaris(BarisDuaKolom(kiri, kanan));
            kartu.GestureRecognizers.Add(new TapGestureRecognizer
            {
                Command = new Command(async () => await Aksi(u))
            });
            _daftar.Children.Add(kartu);
        }
    }

    private async Task Aksi(Pengguna u)
    {
        var pilih = await Dlg.Pilih(u.Nama, "Ubah", "Hapus");
        if (pilih == "Ubah")
            await Dlg.Buka(UserForm.Buat(_store, u, Beritahu));
        else if (pilih == "Hapus")
        {
            if (!await Dlg.Konfirmasi($"Yakin menghapus pengguna '{u.Nama}'?")) return;
            if (Dlg.Coba(() => _store.HapusPengguna(u.Username, _user.Username))) Beritahu();
        }
    }
}
