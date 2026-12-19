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
        this.Width = this.ActualWidth;
        this.Height = this.ActualHeight;
        c.Width = this.Width;
        c.Height = this.Height;
        t.Width = this.Width;
        t.Height = this.Height * (1.0 / 10.0);
        t.FontSize = Math.Min(this.Height * 0.72, this.Width / 22.0);
        Canvas.SetLeft(t, 0);
        Canvas.SetTop(t, c.Height * (0.5 / 5.0));
    }

}
