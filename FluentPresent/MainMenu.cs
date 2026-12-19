using Svg;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;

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
                    Source = new SvgImageSource(new Uri("ms-appx:///Assets/icon_foreground")),
                    Stretch = Stretch.Uniform,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Top,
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
        t.Width = this.ActualHeight * (1.0 / 10.0);
        t.Height = this.ActualHeight * (1.0 / 10.0);
        t.FontSize = t.Height * 0.8;
        svgImage.Height = t.Height * (3.0 / 4.0);
        svgImage.Width = svgImage.Height;
        TT.Height = t.Height;
        TT.Width = t.Width + svgImage.Width;
        Canvas.SetLeft(TT, (c.Width - TT.Width) / 2);
        Canvas.SetTop(TT, c.Height * (0.5 / 5.0));
    }

}
