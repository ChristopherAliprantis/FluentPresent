using Svg;

namespace FluentPresent;

public sealed partial class MainMenu : Page
{
    TextBlock t;
    Canvas c;
    Grid co;
    StackPanel TT;
    Image svgImage;
    public MainMenu()
    {
        c = new()
        {

        };
        co = new();
        t = new()
        {
            Foreground = new SolidColorBrush(Color.Black),
            Text = "FluentPresent",
            FontFamily = new FontFamily("ms-appx:///Assets/Fonts/Calibri.ttf#Calibri"),
            TextAlignment = TextAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        TT = new()
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Orientation = Orientation.Horizontal,
            Children =
            {
                t,
                (svgImage = new Image
                {
                    Width = 100,
                    Height = 100,
                    Source = new SvgImageSource(new Uri("ms-appx:///Assets/Icons/icon_foreground")),
                }),

            },
        };
        c.Children.Add(TT);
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
        svgImage.Height = t.Height;
        svgImage.Width = t.Width;
        Canvas.SetLeft(TT, 0);
        Canvas.SetTop(TT, c.Height * (0.5 / 5.0));
    }

}
