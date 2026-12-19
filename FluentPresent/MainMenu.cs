namespace FluentPresent;

public sealed partial class MainMenu : Page
{
    public MainMenu()
    {
        Grid c = new Grid()
        {
            
        };

        this.Loaded += async (sender, e) => await Do();
        this.SizeChanged += async (sender, e) => await Do();
    }

    public async Task Do()
    {

    }

}
