
namespace FluentPresent;

public sealed partial class Start : Page
{
    public Start()
    {
        if (App.ThemeMode == "Light")
        {
            this.Background = new SolidColorBrush(Color.White);
            App.rootFrame.Background = new SolidColorBrush(Color.White);
        }
        else if (App.ThemeMode == "Dark")
        {
            this.Background = new SolidColorBrush(Color.Black);
            App.rootFrame.Background = new SolidColorBrush(Color.Black);
        }
        var sp = new Microsoft.UI.Xaml.Media.Imaging.SvgImageSource(new Uri("ms-appx:///Assets/icon_foreground"));
        var splash= new Microsoft.UI.Xaml.Controls.Image
        {
            Source = sp,
            Height = 40,
            Width = 40,
            Stretch = Microsoft.UI.Xaml.Media.Stretch.Uniform,
            HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Center,
            VerticalAlignment = Microsoft.UI.Xaml.VerticalAlignment.Center
        };
        this.Content = splash;
        this.Loaded +=async(s,e)=>
        {
            splash.Height = this.ActualHeight / 2;
            splash.Width = this.ActualWidth / 4;

            await Task.Delay(2500);

            
            App.rootFrame.Navigate(typeof(MainMenu));
        };
        
        this.SizeChanged += async(s, e) =>
        {
            splash.Height = this.ActualHeight / 2;
            splash.Width = this.ActualWidth / 4;
        };
    }
}
