using System.Diagnostics.CodeAnalysis;
using Microsoft.UI;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Uno.Resizetizer;
using Windows.Devices.Bluetooth.Advertisement;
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
            ThemeMode = tri;
            return tri;
        }

        if (tri == "System")
        {
            ThemeMode = Themes.GetCurrentTheme();
            return ThemeMode;
        }

        ThemeMode = "";
        return ThemeMode;
    }
    public static string Theme { get; set; } = "";
    public static string ThemeMode { get; set; } = "";
    public static async Task<string> LoadTheme()
    {
        string folderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "FluentPresent");

        Directory.CreateDirectory(folderPath);
        var contents = "";
        string filePath = Path.Combine(folderPath, "theme.txt");
        if (File.Exists(filePath))
        {
            contents = (await File.ReadAllTextAsync(filePath)).Trim();
            if (contents == "Dark" || contents == "Light" || contents == "System")
            {
                Theme = contents;
                return contents;
            }
        }
        else
        {
            contents = "System";
            await Settings.UpdateTheme(contents);
        }
        Theme = contents;
        return contents;
    }

    public static Window? MainWindow { get; private set; }
    public static Frame rootFrame = null;
    protected IHost? Host { get; private set; }

    [SuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "Uno.Extensions APIs are used in a way that is safe for trimming in this template context.")]
    protected override async void OnLaunched(LaunchActivatedEventArgs args)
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

        await LoadTheme();
        ThemeMode = LoadThemeMode(App.Theme);

#if DEBUG
        MainWindow.UseStudio();
#endif
        MainWindow.SetWindowIcon();

        Host = builder.Build();
        
        // Do not repeat app initialization when the Window already has content,
        // just ensure that the window is active
        if (MainWindow.Content is Frame frame)
        {
            rootFrame = frame;
        }
        else
        {
            // Create a Frame to act as the navigation context and navigate to the first page
            rootFrame = new Frame();

            // Place the frame in the current Window
            MainWindow.Content = rootFrame;
        }

        ApplyRootFrameTheme();

        if (MainWindow.AppWindow.Presenter is Microsoft.UI.Windowing.OverlappedPresenter presenter)
        {
            presenter.SetBorderAndTitleBar(hasBorder: true, hasTitleBar: true);
        }

            ApplyRootFrameTheme();
            rootFrame.Navigate(typeof(Start), args.Arguments);

            // Ensure the current window is active
            MainWindow.Activate();


    }

    public static async Task Set()
    {
        await LoadTheme();
        ThemeMode = LoadThemeMode(App.Theme);
        ApplyRootFrameTheme();
    }

    public static void ApplyRootFrameTheme()
    {
        if (rootFrame is null)
        {
            return;
        }

        if (ThemeMode == "Light")
        {
            rootFrame.RequestedTheme = ElementTheme.Light;
            rootFrame.Background = new SolidColorBrush(Color.White);
        }
        else if (ThemeMode == "Dark")
        {
            rootFrame.RequestedTheme = ElementTheme.Dark;
            rootFrame.Background = new SolidColorBrush(Color.Black);
        }
    }
}
