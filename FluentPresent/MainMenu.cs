using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;

namespace FluentPresent;

public sealed partial class MainMenu : Page
{
    TextBlock t;
    Canvas c;
    Grid co;
    Button y;
    Button ys;

    Button xs;
    TextBox pathbox;
    StackPanel P;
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
        App.Themes.ThemeChanged += async (s, e) =>
        {
            await TD();
        };

        y = new()
        {
            Content = "Open Project",
            HorizontalContentAlignment = HorizontalAlignment.Center
        };
        y.Click += async (sender, e) => await C();
        ys = new()
        {
            Content = "Settings",
            HorizontalContentAlignment = HorizontalAlignment.Center
        };
        ys.Click += async (sender, e) => App.rootFrame.Navigate(typeof(Settings));
        xs = new()
        {
            Content = "Create New Project",
            HorizontalContentAlignment = HorizontalAlignment.Center
        };
        xs.Click += async (sender, e) =>
        {
            var inputTextBox = new TextBox
            {
                PlaceholderText = "Project Path(ends in .fpf)",
                AcceptsReturn = false
            };
            var inputTextBox2 = new TextBox
            {
                PlaceholderText = "Project Name",
                AcceptsReturn = false
            };
            var wrap = new StackPanel
            {
                Orientation = Orientation.Vertical,
                Spacing = this.ActualHeight  / 70.0,
                Children =
                {
                    inputTextBox,
                    inputTextBox2
                }
            };

            var dialog = new ContentDialog
            {
                Title = "Create project",
                Content = wrap,
                PrimaryButtonText = "Submit",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.Content.XamlRoot 
            };
            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary)
            {
                string enteredText = inputTextBox.Text;
            }
            try
            {
                string p = inputTextBox.Text
                .Replace("\r", "")
                .Replace("\n", ""); ;
                string n = inputTextBox2.Text.Replace("\r", "").Replace("\n", "");
                await File.WriteAllTextAsync(p, $"Name={n};\n");
                // add later

            }
            catch
            {

            }
        };

        pathbox = new()
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            PlaceholderText = "File path",
        };
        pathbox.KeyUp += async (sender, e) =>
        {
            if (e.Key == Windows.System.VirtualKey.Enter)
            {
                await C();
            }
        };
        P = new()
        {
            Width = Double.NaN,
            Height = Double.NaN,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Orientation = Orientation.Vertical,
            Children = { pathbox, y, ys, xs },
        };
        co.Children.Add(P);
        co.Children.Add(TT);
        c.Children.Add(co);

        this.Loaded += async (sender, e) => await Do();
        this.SizeChanged += async (sender, e) => await Do();

        this.Content = c;
    }

    public async Task Do()
    {
        await TD();
        TT.Spacing = 0;
        c.Width = this.ActualWidth;
        c.Height = this.ActualHeight;
        co.Width = c.Width;
        co.Height = c.Height;
        t.Height = this.ActualHeight * (2.0 / 10.0);
        t.Width = Double.NaN;
        pathbox.Height = t.Height / 3.0;
        pathbox.Width = co.Width * 0.5;
        pathbox.FontSize = pathbox.Height * 0.4;
        pathbox.Height = t.Height / 3.4;
        y.Height = pathbox.Height;
        y.Width = pathbox.Width;
        y.FontSize = pathbox.FontSize;
        ys.Height = pathbox.Height;
        ys.Width = pathbox.Width;
        ys.FontSize = pathbox.FontSize;
        xs.Height = pathbox.Height;
        xs.Width = pathbox.Width;
        xs.FontSize = pathbox.FontSize;
        t.FontSize = t.Height * 0.29;
        P.Spacing = co.Height / 80.0;
        svgImage.Height = t.Height * (1.45 / 5.0);
        svgImage.Width = svgImage.Height;
        TT.Height = t.Height;
        TT.Width = Double.NaN;
        TT.Margin = new Thickness(0, c.Height * (0.7 / 5.0), 0, 0);
    }

    public async Task C()
    {
        string p = pathbox.Text;
        if (File.Exists(p))
        {
            //add later
        }
    }

    public async Task TD()
    {
        App.ThemeMode = App.LoadThemeMode(App.Theme);
        Colors Brush;
        Colors OBrush;
        if (App.ThemeMode == "Dark")
        {
            Brush = Color.Black;
            OBrush = Color.White;
        }
        else
        {
            Brush = Color.White;
            OBrush = Color.Black;
        }
        t.Foreground = new SolidColorBrush(OBrush);
        y.Foreground = new SolidColorBrush(OBrush);
        ys.Foreground = new SolidColorBrush(OBrush);
        pathbox.Foreground = new SolidColorBrush(OBrush);
        pathbox.Background = new SolidColorBrush(Brush);
        c.Background = new SolidColorBrush(Brush);
        co.Background = new SolidColorBrush(Brush);
        App.rootFrame.Background = new SolidColorBrush(Brush);

    }

    }
