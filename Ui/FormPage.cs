namespace SmkMart.Mobile.Ui;

public class FormPage : ContentPage
{
    private readonly Func<bool> _simpan;
    private readonly Action? _selesai;

    public FormPage(string judul, IEnumerable<View> isi, Func<bool> simpan, string okTeks = "Simpan", Action? selesai = null)
    {
        _simpan = simpan;
        _selesai = selesai;
        BackgroundColor = M3.Latar;
        SafeAreaEdges = SafeAreaEdges.Container;

        var kolom = new VerticalStackLayout { Spacing = 14, Padding = new Thickness(20, 8, 20, 24) };
        foreach (var v in isi) kolom.Children.Add(v);

        var bawah = new HorizontalStackLayout
        {
            Spacing = 10,
            HorizontalOptions = LayoutOptions.End,
            Padding = new Thickness(20, 10, 20, 14),
            Children =
            {
                M3.Tombol("Batal", () => _ = Dlg.Tutup(), Gaya.Teks),
                M3.Tombol(okTeks, () => _ = SimpanAsync(), Gaya.Terisi)
            }
        };

        var judulBar = M3.Kartu(
            M3.Teks(judul, 22, true, M3.OnPrimaryContainer),
            M3.PrimaryContainer, 32, 22);
        judulBar.Margin = new Thickness(14, 10, 14, 6);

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
        Grid.SetRow(judulBar, 0);
        Grid.SetRow(scroll, 1);
        Grid.SetRow(bawah, 2);
        grid.Children.Add(judulBar);
        grid.Children.Add(scroll);
        grid.Children.Add(bawah);
        Content = grid;
    }

    private async Task SimpanAsync()
    {
        if (!_simpan()) return;
        await Dlg.Tutup();
        _selesai?.Invoke();
    }
}
