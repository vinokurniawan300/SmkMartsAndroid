using SmkMart.Mobile.Ui;

namespace SmkMart.Mobile.Views;

public abstract class PanelDasar : ContentView
{
    public event Action? DataBerubah;

    protected void Beritahu() => DataBerubah?.Invoke();

    public abstract void Segarkan();

    protected static Border KartuBaris(View isi, Color? warna = null) =>
        M3.Kartu(isi, warna ?? M3.Putih, 20, 14);

    protected static View BarisDuaKolom(View kiri, View kanan) => M3.DuaKolom(kiri, kanan);

    protected static Button Fab(string teks, Action klik, Gaya gaya = Gaya.Tersier)
    {
        var b = M3.Tombol(teks, klik, gaya, 56);
        b.HorizontalOptions = LayoutOptions.End;
        b.VerticalOptions = LayoutOptions.End;
        b.Margin = new Thickness(0, 0, 12, 12);
        b.Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.25f, Radius = 8, Offset = new Point(0, 3) };
        return b;
    }

    protected static Grid IsiDenganFab(View atas, View daftar, View? fab)
    {
        var g = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Star)
            }
        };
        Grid.SetRow(atas, 0);
        Grid.SetRow(daftar, 1);
        g.Children.Add(atas);
        g.Children.Add(daftar);
        if (fab != null)
        {
            Grid.SetRow(fab, 1);
            g.Children.Add(fab);
        }
        return g;
    }
}
