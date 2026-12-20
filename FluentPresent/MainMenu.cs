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
            VerticalAlignment = VerticalAlignment.Bottom
        };
        TT = new()
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top,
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
                    VerticalAlignment = VerticalAlignment.Top,
                }),

            },
        };
        co.Children.Add(TT);
        c.Children.Add(co);
        this.Loaded += async (sender, e) => await Do();
        this.SizeChanged += async (sender, e) => await Do();
        this.Content = c;
    }

    public async Task Do()
    {
        c.Width = this.ActualWidth;
        c.Height = this.ActualHeight;
        co.Width = c.Width;
        co.Height = c.Height;
        t.Height = this.ActualHeight * (2.0 / 10.0);
        t.Width = Double.NaN;
        t.FontSize = t.Height * 0.29;
        svgImage.Height = t.Height * (1.45 / 5.0);
        svgImage.Width = svgImage.Height;
        TT.Height = t.Height;
        TT.Width = Double.NaN;
        TT.Margin = new Thickness(0, c.Height * (0.7 / 5.0), 0, 0);
    }

}
