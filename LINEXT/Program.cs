using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LINEXT
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();

            using var scope = host.Services.CreateScope();
            var app = scope.ServiceProvider.GetRequiredService<LinextApplication>();

            var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (sender, e) =>
            {
                e.Cancel = true;
                cts.Cancel();
            };

            await app.RunAsync(cts.Token);
        }

        static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureServices((hostContext, services) =>
                {
                    // Register services
                    services.AddSingleton<IConfigurationManager, ConfigurationManager>();
                    services.AddSingleton<IOpcManager, OpcManager>();
                    services.AddSingleton<ICameraManager, CameraManager>();
                    services.AddSingleton<IImageProcessor, ImageProcessor>();
                    services.AddSingleton<ITreadProcessor, TreadProcessor>();
                    services.AddSingleton<IDataRecorder, DataRecorder>();
                    services.AddSingleton<IDisplayManager, DisplayManager>();
                    services.AddSingleton<LinextApplication>();
                });
    }
}