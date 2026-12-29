using System.Diagnostics.CodeAnalysis;
using Microsoft.UI;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Uno.Resizetizer;
using Windows.UI.ViewManagement;
namespace FluentPresent;
using Path = System.IO.Path;

public partial class App : Application
{
    /// <summary>
    /// Initializes the singleton application object. This is the first line of authored code
    /// executed, and as such is the logical equivalent of main() or WinMain().
    /// </summary>
    public sealed class Themess
    {
        public static UISettings _uiSettings;
        private readonly DispatcherQueue _dispatcherQueue;

        public event EventHandler<string> ThemeChanged;

        public Themess()
        {
            _uiSettings ??= new UISettings();
            _dispatcherQueue = DispatcherQueue.GetForCurrentThread();
            _uiSettings.ColorValuesChanged += OnColorValuesChanged;
        }

        public string GetCurrentTheme()
        {
            var background = _uiSettings.GetColorValue(UIColorType.Background);
            return (background.R == 0 && background.G == 0 && background.B == 0) ? "Dark" : "Light";
        }

        private void OnColorValuesChanged(UISettings sender, object args)
        {
            _dispatcherQueue?.TryEnqueue(() =>
            {
                ThemeChanged?.Invoke(this, GetCurrentTheme());
            });
        }
    }
    public App()
    {
        this.InitializeComponent();
    }
    public static Themess Themes = new Themess();
   
    public static string LoadThemeMode(string tri)
    {
        if (tri == "Dark" || tri == "Light")
        {
            return tri;
        }
        if (tri == "System")
        {
            var themebin = Application.Current.RequestedTheme;
            if (themebin == ApplicationTheme.Dark)
            {
                return "Dark";
            }
            else if (themebin == ApplicationTheme.Light)
            {
                return "Light";
            }
        }
        return "";
    }

    protected Window? MainWindow { get; private set; }
    public static Frame rootFrame;
    protected IHost? Host { get; private set; }

    [SuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "Uno.Extensions APIs are used in a way that is safe for trimming in this template context.")]
    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        // Load WinUI Resources
        Resources.Build(r => r.Merged(
            new XamlControlsResources()));

        // Load Uno Toolkit Resources
        Resources.Build(r => r.Merged(
            new ToolkitResources()));
        var builder = this.CreateBuilder(args)
            .Configure(host => host
#if DEBUG
                // Switch to Development environment when running in DEBUG
                .UseEnvironment(Environments.Development)
#endif
                .UseConfiguration(configure: configBuilder =>
                    configBuilder
                        .EmbeddedSource<App>()
                // .Section<AppConfig>()
                )
                // Enable localization (see appsettings.json for supported languages)
                .UseLocalization()
                .UseHttp((context, services) =>
                {
#if DEBUG
                    // DelegatingHandler will be automatically injected
                    //services.AddTransient<DelegatingHandler, DebugHttpHandler>();
#endif

                })
                .ConfigureServices((context, services) =>
                {
                    // TODO: Register your services
                    //services.AddSingleton<IMyService, MyService>();
                })
            );
        MainWindow = builder.Window;

#if DEBUG
        MainWindow.UseStudio();
#endif
        MainWindow.SetWindowIcon();

        Host = builder.Build();
        
        // Do not repeat app initialization when the Window already has content,
        // just ensure that the window is active
        if (MainWindow.Content is object)
        {
            // Create a Frame to act as the navigation context and navigate to the first page
            rootFrame = new Frame();

            // Place the frame in the current Window
            MainWindow.Content = rootFrame;
        }
        if (MainWindow.AppWindow.Presenter is Microsoft.UI.Windowing.OverlappedPresenter presenter)
        {
            presenter.SetBorderAndTitleBar(hasBorder: true, hasTitleBar: true);
        }

        if (rootFrame.Content == null)
        {
            rootFrame.Navigate(typeof(Start), args.Arguments);
            MainWindow.Activate();

        }
        // Ensure the current window is active
        MainWindow.Activate();
    }
}
