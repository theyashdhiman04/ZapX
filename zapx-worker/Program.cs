using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;
using System;
using System.Threading.Tasks;

namespace ZapX.Worker
{
    class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                Logger.WriteLine($"ZapX Worker service starting...");
                AppDomain.CurrentDomain.UnhandledException += (sender, e) => Logger.WriteLine($"UnhandledException {e.ExceptionObject}");
                await RunTheDotNetWay(args);
            }
            catch (BrokerUnreachableException bue)
            {
                Logger.WriteLine("RabbitMQ broker appears offline. Waiting 5 seconds before retry. Ensure RabbitMQ container starts before the worker.");
                await Task.Delay(TimeSpan.FromSeconds(5));
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"Exception : {ex}");
            }
            Logger.WriteLine($"ZapX Worker exiting. This service should run continuously.");
        }

        async private static Task RunTheDotNetWay(string[] args)
        {
            await Host.CreateDefaultBuilder(args)
                .ConfigureServices((hostBuilderContext, services) =>
                {
                    services.AddSingleton<IMessageProcessor, MessageProcessor>();
                    services.AddTransient<IModel>((provider) => RabbitMQModelFactory.Get());
                    services.AddHostedService<DequeueBackgroudService>();
                    services.AddLogging(options =>
                    {
                        options.AddSimpleConsole(c => { c.UseUtcTimestamp = true; });
                    });
                })
                .UseConsoleLifetime()
                .Build()
                .RunAsync();
            
        }
    }
}