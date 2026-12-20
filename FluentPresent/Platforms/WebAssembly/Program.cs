using Uno.UI.Composition.Skia;
using Uno.UI.Hosting;

namespace FluentPresent;

public class Program
{
    public static async Task Main(string[] args)
    {
        var host = UnoPlatformHostBuilder.Create()
            .App(() => new App())
            .GraphicsBackend(SkiaBackend.CreateGraphicsProvider())
            .UseWebAssembly()
            .Build();

        await host.RunAsync();
    }
}
