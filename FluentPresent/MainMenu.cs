namespace FluentPresent;

public sealed partial class MainMenu : Page
{
    TextBlock t;
    Canvas c;
    public MainMenu()
    {
        c = new()
        {

        };

        t = new()
        {
            Foreground = new SolidColorBrush(Color.Black),
            Text = "FluentPresent",
            FontFamily = new FontFamily("ms-appx:///Assets/Fonts/Calibri.ttf#Calibri"),
            TextAlignment = TextAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        c.Children.Add(t);
        this.Loaded += async (sender, e) => await Do();
        this.SizeChanged += async (sender, e) => await Do();
        this.Content = c;
    }

    public async Task Do()
    {
        c.Width = this.ActualWidth;
        c.Height = this.ActualHeight;
        t.Width = this.ActualWidth;
        t.Height = this.ActualHeight * (1.0 / 10.0);
        t.FontSize = t.Height * 0.8;
        Canvas.SetLeft(t, 0);
        Canvas.SetTop(t, c.Height * (0.5 / 5.0));
    }

}
