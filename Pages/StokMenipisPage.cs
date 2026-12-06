using SmkMart.Mobile.Ui;
using SmkMart.Models;

namespace SmkMart.Mobile.Pages;

public class StokMenipisPage : ContentPage
{
    public StokMenipisPage(List<Barang> daftar)
    {
        BackgroundColor = M3.Latar;
        SafeAreaEdges = SafeAreaEdges.Container;

        var kolom = new VerticalStackLayout { Spacing = 8, Padding = new Thickness(14, 4, 14, 14) };
        foreach (var b in daftar)
        {
            var baris = new VerticalStackLayout
            {
                Spacing = 2,
                Children =
                {
                    M3.Teks(b.Nama, 16, true, M3.Error),
                    M3.Teks($"{b.Kode} • stok {b.Stok} (minimum {b.StokMin})", 13, false, M3.OnSurfaceVariant)
                }
            };
            kolom.Children.Add(M3.Kartu(baris, M3.ErrorContainer, 20, 14));
        }

        var judul = M3.Kartu(M3.Teks("Stok Barang Hampir Habis", 20, true, M3.OnPrimaryContainer),
            M3.ErrorContainer, 32, 20);
        judul.Margin = new Thickness(14, 10, 14, 6);

        var tutup = M3.Tombol("Tutup", () => _ = Dlg.Tutup(), Gaya.Terisi);
        tutup.Margin = new Thickness(20, 8, 20, 14);

        var grid = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Star),
                new RowDefinition(GridLength.Auto)
            }
        };
        var scroll = new ScrollView { Content = kolom };
        Grid.SetRow(judul, 0);
        Grid.SetRow(scroll, 1);
        Grid.SetRow(tutup, 2);
        grid.Children.Add(judul);
        grid.Children.Add(scroll);
        grid.Children.Add(tutup);
        Content = grid;
    }
}
