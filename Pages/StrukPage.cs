using SmkMart.Mobile.Ui;

namespace SmkMart.Mobile.Pages;

public class StrukPage : ContentPage
{
    public StrukPage(string teks, string judul)
    {
        BackgroundColor = M3.Latar;
        SafeAreaEdges = SafeAreaEdges.Container;

        var isi = new Label
        {
            Text = teks,
            FontFamily = "monospace",
            FontSize = 12,
            TextColor = M3.OnSurface,
            LineBreakMode = LineBreakMode.NoWrap
        };

        var kartu = M3.Kartu(new ScrollView { Orientation = ScrollOrientation.Both, Content = isi }, M3.Putih, 28, 16);
        kartu.Margin = new Thickness(14, 6, 14, 6);

        var header = M3.Kartu(M3.Teks(judul, 20, true, M3.OnPrimaryContainer), M3.PrimaryContainer, 32, 20);
        header.Margin = new Thickness(14, 10, 14, 6);

        var tombol = new HorizontalStackLayout
        {
            Spacing = 8,
            HorizontalOptions = LayoutOptions.End,
            Padding = new Thickness(14, 6, 14, 14),
            Children =
            {
                M3.Tombol("Salin", async () =>
                {
                    await Clipboard.Default.SetTextAsync(teks);
                    await Dlg.Info("Struk disalin ke clipboard.");
                }, Gaya.Tonal),
                M3.Tombol("Bagikan", async () =>
                    await Share.Default.RequestAsync(new ShareTextRequest { Text = teks, Title = judul }), Gaya.Tonal),
                M3.Tombol("Tutup", () => _ = Dlg.Tutup(), Gaya.Terisi)
            }
        };

        var grid = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Star),
                new RowDefinition(GridLength.Auto)
            }
        };
        Grid.SetRow(header, 0);
        Grid.SetRow(kartu, 1);
        Grid.SetRow(tombol, 2);
        grid.Children.Add(header);
        grid.Children.Add(kartu);
        grid.Children.Add(tombol);
        Content = grid;
    }
}
