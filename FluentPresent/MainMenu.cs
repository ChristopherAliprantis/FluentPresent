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
        t.Width = this.Width / 7;
        t.Height = this.Height * (1 / 5);
        t.FontSize = this.Height * 0.72;
        Canvas.SetLeft(t, c.Width / 2);
        Canvas.SetTop(t, c.Height * (3/5));
    }

}
